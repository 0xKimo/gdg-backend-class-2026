# GDG Backend Class Wall

A tiny website built by a class. Every student of the GDG on Campus Canadian International College **Backend Track (2026)** adds one C# file. The site shows a box per student; click a box to meet them, try their functions and read their code.

**The wall:** https://trimbex.github.io/gdg-backend-class-2026/

(Session 5, Git & GitHub: this repo is how you practice branches, pull requests, code review and CI like in a real team.)

## How it works

```
src/ClassWall.Core/            IStudent.cs (the contract), StudentRegistry.cs (finds students automatically)
src/ClassWall.Core/Students/   _Template.cs, <YourName>.cs   <- the ONLY place students write
src/ClassWall.Web/             the website (Blazor WebAssembly, static); students never touch it
tests/ClassWall.Tests/         xUnit tests that run against every student
.github/workflows/             pr.yml (checks every PR), deploy.yml (publishes the wall on every merge)
```

- Each student implements `IStudent`: a profile (`Name`, `GitHubUsername`, `Bio`) and six small functions (`Greet`, `GradeFor`, `FizzBuzz`, `CountVowels`, `WordCount`, `EvenSorted`). The exact behavior of each function is written in the comments of `IStudent.cs`.
- Students are found automatically (the app looks for every class that implements `IStudent`), so there is no shared list to edit and no merge conflicts.
- Classes whose name starts with `_` (the template) are not students. `SampleAda` and `SampleLinus` are instructor examples.

## How to contribute

Read **[CONTRIBUTING.md](CONTRIBUTING.md)**: it has every command, copy-paste ready.

## Rules

1. One pull request changes **one file**: `src/ClassWall.Core/Students/<YourName>.cs`.
2. The class name and file name come from your GitHub username, and `GitHubUsername` in the file must be yours.
3. No files, network, `Console`, threads or `while (true)` in your code (it runs in visitors' browsers).
4. Never push to `main`. Work on `feature/add-<username>`, open a PR, get one approval, then merge.
5. Be kind in reviews: specific, helpful, questions instead of orders.

## What CI checks on every PR (`pr.yml`)

| Check | What it verifies |
|---|---|
| `guards` | exactly one file changed, in `Students/`; file name = class name = your username; `GitHubUsername` = PR author; no forbidden APIs |
| `build-and-test` | `dotnet build -warnaserror`, `dotnet format --verify-no-changes`, `dotnet test` (each test run has a time limit to catch infinite loops) |

The guards are skipped for instructors: the repo owner (`Trimbex`) and anyone listed in the repository variable `INSTRUCTORS`. Build, format and tests always run.

Run it all locally:

```
dotnet build -warnaserror
dotnet format --verify-no-changes
dotnet test
dotnet run --project src/ClassWall.Web
```

## Instructor: repo setup (manual, once)

The repo is a **public repository on a personal account** (`Trimbex/gdg-backend-class-2026`): Pages, Actions and rulesets are free for public repos. Nothing below can be set from code; do it in the GitHub UI.

1. **Create the repo** `gdg-backend-class-2026`, public, then push this folder as its root. If you rename the repo, also change `BASE_PATH` in `.github/workflows/deploy.yml`, and the URLs in this README and `CONTRIBUTING.md`.
2. **Pages:** Settings > Pages > Build and deployment > Source = **GitHub Actions**. First deploy runs on the first push to `main` (check the Actions tab; approve the `github-pages` environment if asked).
3. **Collaborators (not a team):** personal accounts have no teams. Add every student under Settings > Collaborators > Add people with the **Write** role, or run `sessions/session-05/scripts/invite-students.sh usernames.txt` (see below). Lowest-friction way to get exact usernames: students comment `me` on the pinned sign-up issue #2, then `collect-usernames.sh 2 > usernames.txt` (check the list: the repo is public, anyone can comment). Students must accept the invitation (email, or `https://github.com/Trimbex/gdg-backend-class-2026/invitations`); invitations expire after 7 days.
4. **Ruleset on `main`:** Settings > Rules > Rulesets > New branch ruleset, target `main`, enforcement **Active**:
   - Restrict deletions; **Block force pushes**
   - **Require a pull request before merging**: required approvals **1**; dismiss stale approvals on new commits; **Require review from Code Owners** (see `.github/CODEOWNERS`: workflows, tests, web app and the contract need you; student files are unowned so a classmate's approval is enough)
   - **Require status checks to pass**: add `guards` and `build-and-test` (they appear in the list after the first PR run). Leave **"Require branches to be up to date" off**: each student only changes their own file, and with it on every merge would force all other open PRs to update, re-run CI and get re-approved
   - Allow **Squash** merges only (Settings > General > Pull Requests)
   - Do not add yourself as a bypass actor if you want the same rules as students; on a personal repo the owner can always bypass, which is handy for fixes.
5. **Actions settings:** Settings > Actions > General: *Fork pull request workflows from outside collaborators* = **Require approval for all outside collaborators**; Workflow permissions = **Read repository contents** (the workflows request what they need). Leave "Allow GitHub Actions to create and approve pull requests" **off**.
6. **Repository variable (optional):** Settings > Secrets and variables > Actions > Variables > `INSTRUCTORS` = comma-separated GitHub usernames of TAs (exempt from student guards).
7. **Labels / issue template:** the `add-me` label is created automatically on first use; nothing else to set.
8. **Security note:** a PR from a collaborator runs the workflow file *from the PR*, so a student could edit `pr.yml` to skip the guards. Protection: CODEOWNERS (rule 4) forces an instructor approval for any file outside `Students/`. Keep "Require review from Code Owners" on.

### Inviting students from the Classroom export

Put one GitHub username per line in `usernames.txt`, then (needs the GitHub CLI, logged in as `Trimbex`):

```
bash sessions/session-05/scripts/invite-students.sh usernames.txt --dry-run
bash sessions/session-05/scripts/invite-students.sh usernames.txt
```

It calls `PUT repos/Trimbex/gdg-backend-class-2026/collaborators/{username}` with `permission=push`. GitHub caps invitations at roughly 50 per 24 hours: for bigger classes run it again on the next day (already-invited people are reported, not duplicated).

### Before the session

- Run the invite script a few days earlier (invitations last 7 days).
- Check the Actions tab: `deploy.yml` green, wall URL opens.
- Open a test PR from a second account (or ask a TA) once, to confirm that `guards` and `build-and-test` appear as required checks.
