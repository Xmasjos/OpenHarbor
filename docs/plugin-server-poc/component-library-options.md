# React Component Library Options

## Recommendation

Use Ant Design as the visual implementation for Dock's shared UI components in the PoC. It is a good match for the project's operational/admin workflows, includes mature forms and upload controls, and the project is already familiar to the maintainer.

**Decision: Ant Design is selected for Dock.**

Keep the plugin-server UI contract library-neutral. App plugins import the host's semantic components (`Button`, `Input`, `Form`, `Upload`, and so on); Dock maps those abstractions to Ant Design. Do not make application plugins import `antd` directly. This lets a replacement dashboard use another visual library without rebuilding app plugins.

## Options

| Library | License | Strengths for this project | Tradeoffs |
| --- | --- | --- | --- |
| [Ant Design](https://ant.design/docs/react/introduce) | MIT | Comprehensive enterprise-oriented controls; mature Form, Upload, Switch, Checkbox, and layout components; familiar to the maintainer. | Strong visual identity, so Dock needs its own theme and desktop shell. Its docs recommend a build tool for modular imports; the host should serve compiled assets and never fetch packages at runtime. |
| [Mantine](https://mantine.dev/) | MIT | Broad, customizable component set; theming through `MantineProvider`; useful forms, inputs, file input, and hooks. | Less familiar to the maintainer; mapping the host's `Upload` abstraction may require composing its file-input primitives with upload state. |
| [MUI Material UI](https://mui.com/material-ui/getting-started/) | MIT for Material UI core | Mature React components and a well-defined `ThemeProvider`; large ecosystem and thorough docs. | Material Design is visually recognizable and may take more theming to achieve the desired Linux desktop feel. Some advanced MUI X products are separately licensed; the core library is sufficient for the current component set. |

## Runtime Fit

All three can be used behind Dock's React context provider. Dock supplies the concrete Ant Design component implementations; app modules consume only the host's shared component wrappers and React runtime. Bundle/build library assets into Dock's compiled plugin bundle, serve them locally, and keep package-manager or registry access out of server runtime. Plugin authors may use any build tool, but the plugin contract does not require one.

## Primary Sources

- [Ant Design React overview](https://ant.design/docs/react/introduce), [theming](https://ant.design/docs/react/customize-theme), and [MIT license](https://github.com/ant-design/ant-design/blob/master/LICENSE).
- [Mantine component library](https://mantine.dev/), [MantineProvider theming](https://mantine.dev/theming/mantine-provider/), and [MIT license](https://github.com/mantinedev/mantine/blob/master/LICENSE).
- [MUI Material UI overview](https://mui.com/material-ui/getting-started/), [theming](https://mui.com/material-ui/customization/theming/), [MIT license](https://github.com/mui/material-ui/blob/master/LICENSE), and [MUI X licensing](https://mui.com/x/introduction/licensing/) (Community is MIT; Pro/Premium are commercial).