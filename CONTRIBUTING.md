# Contributing

Read [AGENTS.md](AGENTS.md) first. Its rules apply to people and AI agents alike.

## Branches

| Branch | Purpose | Receives |
| --- | --- | --- |
| `main` | Released, stable code | Pull requests from `develop` or `hotfix/*` |
| `develop` | Integration; default branch | Pull requests from short-lived branches |
| `feature/*`, `fix/*`, `docs/*`, `chore/*` | One issue each | Direct pushes by their author |
| `hotfix/*` | Urgent fix, created from `main` | Direct pushes by their author |

Nobody pushes directly to `main` or `develop`. Name branches after the issue,
for example `feature/12-clock-island`.

## Making a change

1. Pick or open an issue with acceptance criteria, and assign it to yourself.
2. Create a branch from an up-to-date `develop`.
3. Keep the change focused and update the affected documentation.
4. Open a pull request to `develop` and complete its template.
5. Felix, the repository owner, must approve every pull request opened by someone
   else. Pull requests opened by Felix need no approval. CI must pass and conversations
   must be resolved in every case.
6. Squash and merge.

To release, open a pull request from `develop` to `main` and use a merge commit.
After a hotfix reaches `main`, open another pull request to bring it to `develop`.

## Commits and pull request titles

Use [Conventional Commits](https://www.conventionalcommits.org/):

```text
feat(clock): add 24-hour format
fix(appbar): release reserved space on exit
```

Allowed types: `feat`, `fix`, `docs`, `refactor`, `perf`, `test`, `build`, `ci`,
`chore`, `revert`.

## Definition of ready

- The user story explains who needs it, what they need and why.
- Acceptance criteria can be checked.
- Dependencies are known and the work fits in one pull request.

## Definition of done

- Every acceptance criterion is met.
- Build, formatting and tests pass.
- Windows behavior was checked on Windows 11, or the gap is stated.
- Idle CPU and memory were measured when relevant.
- Documentation is up to date.
- Felix approved the change, unless Felix opened the pull request.

## License

By contributing, you agree that your contribution is licensed under the
[GNU General Public License v3.0](LICENSE), the license of this project. Only
submit work that you have the right to license this way.
