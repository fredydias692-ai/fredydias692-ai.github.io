# Claude Code Settings

## Skills

This project has skills installed at `.claude/skills/`. Invoke them proactively:

- Before any multi-step task or work session, invoke **task-observer** to capture improvement opportunities.
- When editing prose or copy, invoke **stop-slop** and **writing-guidelines** to remove AI writing patterns and enforce voice/tone.
- When editing HTML/CSS/UI, invoke **web-design-guidelines** to check accessibility, performance, and UX.
- When looking for functionality that might exist as an installable skill, invoke **find-skills**.
- Use **claude-memory-skill** (`/mem load`, `/mem save`, `/mem recall`) to persist context across sessions.
