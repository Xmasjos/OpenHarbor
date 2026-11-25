---
name: csharp
description: Use whenever implementing, editing, or refactoring C# code; apply these conventions and validation guidance to every C# change.
---

# C#

- Use types to make ownership and behavior explicit. Give each type one lifetime and an explicit interface; bind application or operation inputs once, and pass only step-varying inputs to each step.
- Name classes for their specific responsibility. Avoid `Service` and vague suffixes such as `Base`.
- Prefix interfaces with `I`. Prefer primary constructors and file-scoped namespaces; follow `.editorconfig`.
- Avoid static helpers unless necessary. Use `sealed` only when extension is a design concern.
- After changing C#, inspect diagnostics and analyzer results for affected files. Build when those are unavailable, changes affect project-wide compilation or generated code, or final verification is needed.
