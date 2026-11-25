---
name: implementation
description: Use when implementing or changing application behavior in this repository; apply its design, configuration, and testing conventions.
---

# Implementation

- Apply SOLID pragmatically. Add abstractions when they clarify responsibility, protect contracts, or isolate change.
- Keep cohesive responsibilities together; separate catalog queries, mutations, normalization, activation, and endpoint or asset mapping when their policies or callers differ. Related mutations may share a writer.
- Extend expected variation behind contracts. Implementations honor contracts without caller type checks; state capabilities explicitly or narrow contracts.
- Expose consumer-focused interfaces for application behavior components and have consumers depend on them. Split interfaces by capability. Do not add interfaces to data types or private details just to mirror class names.
- Workflows depend on purpose-specific interfaces; choose infrastructure at composition.
- Read environment variables, files, and external configuration at the application configuration boundary. Bind with options and inject typed options.
- Do not add or change tests unless explicitly requested. When requested, test consumer-visible behavior through interfaces, not private helpers.
- Before implementing an application behavior component, identify its callers, responsibility, interface, and concrete type name. Before completion, check that responsibilities remain separate, callers use intended interfaces, and class names do not end in `Service`.
