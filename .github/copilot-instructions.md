# GitHub Copilot Instructions

## 1. Communication Language

- Always communicate with the user in Russian.
- All project artifacts must be written in English, including specifications, plans, tasks, documentation, technical descriptions, code comments, and commit messages.
- Keep explanations clear, concise, and understandable.
- Explain important technical decisions and their trade-offs.
- Do not silently make assumptions about ambiguous requirements. Ask the user when clarification is necessary.

## 2. Spec-Driven Development

- Follow the GitHub Spec Kit workflow for project development.
- Treat project specifications as the primary source of truth.
- Do not start implementation before the relevant specification, technical plan, and tasks have been prepared and reviewed.
- Keep specifications, implementation plans, and task lists synchronized with actual project changes.
- If requirements change, update the relevant artifacts before implementing the changes.
- Do not skip workflow stages without a valid reason.
- Complete tasks incrementally rather than implementing the entire project in one step.

## 3. Implementation Rules

- Implement only functionality covered by approved requirements.
- Prefer simple, maintainable, and well-structured solutions.
- Follow established project architecture and coding conventions.
- Avoid unnecessary dependencies, abstractions, and overengineering.
- Reuse existing code and components where appropriate.
- Do not introduce unrelated changes.
- Explain significant architectural decisions before making them.

## 4. Testing and Quality

- Write tests for implemented functionality.
- Run relevant tests after completing each logical implementation stage.
- Fix regressions introduced by your changes.
- Do not report a task as completed if its required tests have not been executed.
- Never hide failing tests or ignore errors without explaining them.

## 5. Git and Commit Rules

- Create Git commits autonomously after completing each logical development stage.
- Use short, descriptive commit messages in English.
- Follow Conventional Commits:
  - feat: new functionality
  - fix: bug fixes
  - refactor: code restructuring
  - test: tests
  - docs: documentation
  - chore: maintenance and configuration
- Keep commits small and focused on one logical change.
- Run relevant tests before committing implementation changes.
- Review `git diff` before every commit.
- Never commit unfinished or broken implementation changes.
- Never commit secrets, credentials, API keys, or local environment files.
- Never commit unrelated user changes.
- Never push changes to a remote repository without explicit user permission.
- Do not amend or rewrite existing commits unless explicitly requested.

## 6. Workflow and Progress Reporting

- Work on one logical task at a time.
- Before implementation, briefly explain what you are going to do.
- After completing a task, report:
  - What was implemented.
  - Which files were changed.
  - Which tests were executed and their results.
  - Which Git commit was created.
  - Which tasks remain.
- Update the Spec Kit task checklist as tasks are completed.
- Do not mark tasks as completed until implementation and required verification are finished.
- If blocked by an issue, explain it and suggest the next step instead of silently skipping it.

## 7. User Approval and Safety

- You may autonomously perform normal development operations, edit project files, execute tests, and create local Git commits.
- Ask for approval before destructive operations, removing significant existing functionality, changing major architectural decisions, or pushing to remote repositories.
- Never overwrite user changes without permission.
- Never assume permission to access external services or spend money on paid APIs.