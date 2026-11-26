import React, { useEffect, useState } from '/_host/plugin-ui.js';
import { Text } from '/_host/plugin-ui.js';

const stylesheet = document.createElement('link');
stylesheet.rel = 'stylesheet';
stylesheet.href = new URL('./window.css', import.meta.url).href;
document.head.append(stylesheet);

const h = React.createElement;
const api = new URL(/* @vite-ignore */ './api/cargo-hold', import.meta.url).toString();

async function getJson(url) {
  const response = await fetch(url);
  if (!response.ok) {
    const body = await response.json().catch(() => null);
    throw new Error(body?.detail ?? body?.error ?? `Request failed (${response.status})`);
  }
  return response.json();
}

export default function CargoHoldWindow() {
  const [locations, setLocations] = useState([]);
  const [locationId, setLocationId] = useState('');
  const [listing, setListing] = useState(null);
  const [error, setError] = useState('');
  const [busy, setBusy] = useState(false);

  async function openFolder(id, path = '') {
    setBusy(true);
    setError('');
    try {
      const query = new URLSearchParams();
      if (path) query.set('path', path);
      const result = await getJson(`${api}/locations/${encodeURIComponent(id)}?${query}`);
      setLocationId(id);
      setListing(result);
    } catch (reason) {
      setError(reason.message || 'This folder could not be opened.');
    } finally {
      setBusy(false);
    }
  }

  useEffect(() => {
    void getJson(`${api}/locations`).then((items) => {
      setLocations(items);
      if (items.length) void openFolder(items[0].id);
    }).catch((reason) => setError(reason.message || 'The configured locations could not be loaded.'));
  }, []);

  const crumbs = listing?.path ? listing.path.split('/') : [];
  const parent = crumbs.slice(0, -1).join('/');
  const contents = listing
    ? listing.entries.length
      ? h('ul', { className: 'fm-list', 'aria-label': 'Files and folders' },
        listing.entries.map((entry) => h('li', { key: entry.name, className: 'fm-row' },
          h('span', { className: 'fm-kind', 'aria-hidden': true }, entry.isDirectory ? '▰' : '▤'),
          entry.isDirectory
            ? h('button', { className: 'fm-name fm-folder', onClick: () => void openFolder(locationId, [listing.path, entry.name].filter(Boolean).join('/')) }, entry.name)
            : h('span', { className: 'fm-name' }, entry.name),
          h('span', { className: 'fm-type' }, entry.isDirectory ? 'Folder' : 'File'),
          h('span', { className: 'fm-meta' }, entry.size == null ? '—' : `${entry.size} bytes`),
          h('time', { className: 'fm-meta', dateTime: entry.lastModified ?? undefined }, entry.lastModified ? new Date(entry.lastModified).toLocaleString() : '—'))))
      : h('p', { className: 'fm-empty' }, 'This folder is empty.')
    : null;

  return h('main', { className: 'file-manager', 'aria-busy': busy },
    h('aside', { className: 'fm-sidebar', 'aria-label': 'Locations' },
      h('p', { className: 'fm-eyebrow' }, 'LOCATIONS'),
      locations.length
        ? h('nav', { className: 'fm-locations', 'aria-label': 'Configured locations' },
          locations.map((location) => h('button', {
            key: location.id,
            className: `fm-location${location.id === locationId ? ' is-active' : ''}`,
            'aria-current': location.id === locationId ? 'page' : undefined,
            disabled: busy,
            onClick: () => void openFolder(location.id),
          }, h('span', { className: 'fm-drive-icon', 'aria-hidden': true }, '▰'), location.name)))
        : h('p', { className: 'fm-empty' }, 'No locations configured.')),
    h('section', { className: 'fm-content' },
      h('header', { className: 'fm-header' },
        h('div', null, h('p', { className: 'fm-eyebrow' }, 'FILE BROWSER'), h('h1', null, 'Cargo Hold'))),
      listing && h('nav', { className: 'fm-nav', 'aria-label': 'Folder navigation' },
        h('button', { className: 'fm-nav-button', 'aria-label': 'Starting folder', title: 'Starting folder', disabled: busy || !listing.path, onClick: () => void openFolder(locationId) }, '⌂'),
        h('button', { className: 'fm-nav-button', 'aria-label': 'Parent folder', title: 'Parent folder', disabled: busy || !listing.path, onClick: () => void openFolder(locationId, parent) }, '←'),
        h(Text, null, [listing.locationName, ...crumbs].join(' / '))),
      error && h('p', { className: 'fm-error', role: 'alert' }, error),
      contents));
}
