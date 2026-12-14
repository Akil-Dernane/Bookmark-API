# Contributing to Bookmark API

## 1. Branching Strategy

This project follows **GitHub Flow**.

- `main` must always contain stable, integrated work.
- Every change must be developed on a separate branch.
- All changes enter `main` through a Pull Request (PR).
- Direct pushes to `main` are not allowed.
- Branches are deleted after their PRs are merged.

## 2. Branch Naming

Use the following prefixes:

| Prefix | Purpose | Example |
|---|---|---|
| `feature/` | New functionality | `feature/create-collections` |
| `fix/` | Bug fixes | `fix/duplicate-bookmark-url` |
| `docs/` | Documentation changes | `docs/update-readme` |
| `chore/` | Maintenance and configuration | `chore/update-packages` |
| `hotfix/` | Urgent fixes after a release | `hotfix/fix-bookmark-validation` |

Branch names should be lowercase and use hyphens to separate words.

## 3. Commit Message Convention

This project uses **Conventional Commits**.

Format:

`type: short description`

Common types:

| Type | Purpose |
|---|---|
| `feat` | New functionality |
| `fix` | Bug fix |
| `docs` | Documentation |
| `refactor` | Code restructuring without behavior changes |
| `chore` | Maintenance and configuration |
| `style` | Formatting changes |
| `perf` | Performance improvements |

Examples:

- `feat: add collection creation`
- `fix: prevent duplicate bookmark URLs`
- `docs: add contribution guidelines`
- `chore: configure docker compose`

Commits should be focused and describe one logical change.

## 4. Pull Request Rules

Every change must follow this workflow:

1. Create a GitHub Issue describing the task.
2. Create a branch from the latest `main`.
3. Implement the change and commit it.
4. Push the branch and open a PR.
5. Link the issue using `Closes #N`.
6. Complete the PR template.
7. Review the changes before requesting a merge.
8. Merge using **Squash and merge**.
9. Delete the merged branch.

Additional rules:

- Each PR must have one clear purpose.
- Keep PRs small, aiming for a few hundred changed lines at most.
- Describe what changed, why it changed, and how to test it.
- Do not merge changes that have unresolved problems.
- Do not push directly to `main`.

## 5. Merge Strategy

The project uses **Squash and merge**.

All commits from a PR are combined into one commit on `main`.

This keeps the main branch history concise and makes individual changes easier to understand and revert.

Merged branches should be deleted.

## 6. Versioning and Releases

This project follows **Semantic Versioning (SemVer)**:

`MAJOR.MINOR.PATCH`

- **MAJOR:** Incompatible or breaking API changes.
- **MINOR:** New functionality that remains backward-compatible.
- **PATCH:** Backward-compatible bug fixes.

Every release must use an annotated Git tag and have a corresponding GitHub Release.

Required project milestones:

| Version | Milestone |
|---|---|
| `v0.1.0` | First working feature slice |
| `v0.2.0` | All required features working in Docker |
| `v1.0.0` | Final version with reverse proxy and HTTPS |
| `v1.0.1` | Post-release hotfix |

Docker image tags must correspond to the project release versions.

## 7. General Rules

- Never commit passwords, API keys, connection secrets, or other sensitive information.
- Keep changes consistent with the project's architecture and requirements.
- Update documentation when a change affects project setup or usage.
- Keep the Git history understandable and focused.

