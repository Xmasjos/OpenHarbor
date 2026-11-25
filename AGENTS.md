# Repository guidance

- Keep this file and [GLOSSARY.md](GLOSSARY.md) concise. AGENTS.md holds repository-wide working guidance; GLOSSARY.md holds shared domain terms only.
- Put behavior in code when practical. Put necessary explanations and specifications in focused documents; do not turn the glossary into a spec or duplicate code and docs.
- Read GLOSSARY.md when changing domain language. Update it when a shared term or domain boundary changes.
- For plugin-server behavior, consult the relevant spec in `docs/plugin-server-poc/`; `main.md` is the overview. `CONTEXT.md` is background reference.
- Keep changes within the affected project. The solution targets .NET 10; follow existing project conventions and dependencies.
- Do not run builds or tests unless explicitly asked. When verification is needed, prefer .NET analyzers and linting where available.
- Keep responses concise unless the work requires a fuller explanation.
