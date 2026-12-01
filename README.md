# GDG Backend Class Wall

A tiny website built by a class. Every student of the GDG on Campus Canadian International College **Backend Track (2026)** adds one C# file. The site shows a box per student; click a box to meet them, try their functions and read their code.

**The wall:** https://trimbex.github.io/gdg-backend-class-2026/

(Session 5, Git & GitHub: this repo is how you practice forks, branches, pull requests, code review and CI like in a real open-source project.)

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

1. **Fork** this repo (you are not added as a collaborator), clone your fork, work on `feature/add-<username>` and open a pull request from your fork into `main`.
2. One pull request changes **one file**: `src/ClassWall.Core/Students/<YourName>.cs`.
3. The class name and file name come from your GitHub username, and `GitHubUsername` in the file must be yours.
4. No files, network, `Console`, threads or `while (true)` in your code (it runs in visitors' browsers).
5. Never touch `main` directly. Your PR needs the instructor's approval and green checks; **the instructor merges it** (students cannot).
6. The checks run by themselves on every push to your PR (a minute or two). You can push as often as you like; test locally with `dotnet test` for faster feedback.
7. Be kind in reviews: specific, helpful, questions instead of orders. Reviewing one classmate's PR is part of the assignment (it counts for the assignment, but only the instructor's approval unlocks the merge).

## What CI checks on every PR (`pr.yml`)

| Check | What it verifies |
|---|---|
| `guards` | exactly one file changed, in `Students/`; file name = class name = your username; `GitHubUsername` = PR author; no forbidden APIs |
| `build-and-test` | `dotnet build -warnaserror`, `dotnet format --verify-no-changes`, `dotnet test` (each test run has a time limit to catch infinite loops) |

`pr.yml` runs on `pull_request_target`, so PRs from forks are checked automatically, with the workflow and scripts taken from `main` (see "Security notes"). The guards are skipped for instructors: the repo owner (`Trimbex`) and anyone listed in the repository variable `INSTRUCTORS`. Build, format and tests always run.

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
3. **No collaborators, no invitations.** Students fork the repo, push to their fork and open a PR into `main`. You stay the only collaborator. Nothing to sign up for, nothing to accept: on a public repo anybody can fork and open issues.
4. **Ruleset on `main`:** Settings > Rules > Rulesets > New branch ruleset, target `main`, enforcement **Active**:
   - Restrict deletions; **Block force pushes**
   - **Require a pull request before merging**: required approvals **1**; dismiss stale approvals on new commits; **Require review from Code Owners** (see `.github/CODEOWNERS`). Only approvals from people with write access count, i.e. only yours: a classmate's approval is welcome feedback and counts for the assignment, but does not unlock the merge.
   - **Require status checks to pass**: add `guards` and `build-and-test` (they appear in the list after the first PR run). Leave **"Require branches to be up to date" off**: each student only changes their own file, and with it on every merge would force all other open PRs to update and re-run CI
   - Allow **Squash** merges only (Settings > General > Pull Requests)
   - Do not add yourself as a bypass actor if you want the same rules as students; on a personal repo the owner can always bypass, which is handy for fixes.
5. **Actions settings:** Settings > Actions > General: Workflow permissions = **Read repository contents** (the workflows request what they need). Leave "Allow GitHub Actions to create and approve pull requests" **off**. The *fork pull request workflows approval* setting no longer matters: `pull_request_target` runs are not held for approval.
6. **Repository variable (optional):** Settings > Secrets and variables > Actions > Variables > `INSTRUCTORS` = comma-separated GitHub usernames of TAs (exempt from student guards).
7. **Labels / issue template:** the `add-me` label is created automatically on first use; nothing else to set. Anyone can open an issue on a public repo, so students do not need any special access for that.

### Security notes (fork model)

- **`pr.yml` uses `pull_request_target`.** The checks always run from the workflow and scripts on `main`: a student cannot change them in their PR, and the checks start automatically on every push from a fork (no "Approve and run" button, no waiting).
- **The PR's code is only ever read.** It is checked out with `persist-credentials: false`; the token is read-only (`contents: read`); there are no secrets and no caches in the workflow. Keep it that way: never add secrets, caches, write permissions or a step that runs the PR's own scripts with more rights to `pr.yml`.
- **CODEOWNERS protects the rest** (workflows, tests, web app, the contract, the template): changes there need your review. Keep "Require review from Code Owners" on.
- **The merge script re-checks the files itself.** `merge-ready.sh` never approves or merges a PR that changes anything other than a single file in `src/ClassWall.Core/Students/`. It reads the changed files from the GitHub API, not from CI. Such PRs are printed as "NEEDS MANUAL REVIEW": open the PR and read the diff.

### Running the class: `merge-ready.sh`

Needs the GitHub CLI (`gh`) logged in as `Trimbex` (`gh auth login`), run from Git Bash:

```
bash sessions/session-05/scripts/merge-ready.sh --dry-run    # only prints the plan
bash sessions/session-05/scripts/merge-ready.sh              # prints the plan, then asks "Proceed? [y/N]"
bash sessions/session-05/scripts/merge-ready.sh --yes        # no question
```

It refuses to run unless `gh` is logged in as the repo owner. For every **open, non-draft PR into `main`** it checks:

1. the PR changes **exactly one file** under `src/ClassWall.Core/Students/` (not `_Template.cs`, not `Sample*.cs`), asked from the API;
2. `guards` and `build-and-test` are `success` on the PR's latest commit.

If both hold it approves the PR and squash-merges it (`--match-head-commit`, so a push made after the check blocks the merge). It does not delete branches: they live in the students' forks. Everything else is skipped with a reason (draft, checks pending or failed) or printed as `NEEDS MANUAL REVIEW` with the PR link (wrong files). It first prints a plan table and ends with a summary count.

Rhythm: run it now and then during and after the lab; PRs whose checks are still running are simply picked up by the next run. The student PRs are independent, so any order works.

### Before the session

- Check the Actions tab: `deploy.yml` green, wall URL opens.
- Open a test PR from a second account (or ask a TA) once, from a **fork**, to confirm that the checks start by themselves, that `merge-ready.sh --dry-run` lists the PR, and that `guards` and `build-and-test` appear as required checks.
