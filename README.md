# GDG Backend Class Wall

A tiny website built by a class. Every student of the GDG on Campus Canadian International College **Backend Track (2026)** adds one C# file. The site shows a box per student; click a box to meet them, try their functions and read their code.

**The wall:** https://trimbex.github.io/gdg-backend-class-2026/

(Session 5, Git & GitHub: this repo is how you practice branches, pull requests, code review and CI the way a team does it. Open-source projects use forks; this class uses the team way: you join as a collaborator and push your own branch.)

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

1. **Join once:** comment `me` on the sign-up issue https://github.com/Trimbex/gdg-backend-class-2026/issues/2. An instructor invites you as a collaborator; accept at https://github.com/Trimbex/gdg-backend-class-2026/invitations (valid 7 days).
2. Clone this repo, work on your branch `feature/add-<username>` and open a pull request into `main`.
3. One pull request changes **one file**: `src/ClassWall.Core/Students/<YourName>.cs`.
4. The class name and file name come from your GitHub username, and `GitHubUsername` in the file must be yours.
5. No files, network, `Console`, threads or `while (true)` in your code (it runs in visitors' browsers).
6. Never push to `main` directly. No approval is needed: when **both checks are green**, you mark your PR **Ready for review** and click **Squash and merge**, **Confirm** yourself (your branch is deleted automatically). Your box appears on the wall about 2 minutes later.
7. The checks run by themselves on every push to your PR (a minute or two). You can push as often as you like; test locally with `dotnet test` for faster feedback.
8. Be kind in reviews: specific, helpful, questions instead of orders. Reviewing one classmate's PR is part of the assignment (it does not block anyone's merge).

## What CI checks on every PR (`pr.yml`)

| Check | What it verifies |
|---|---|
| `guards` | exactly one file changed, in `Students/`; file name = class name = your username; `GitHubUsername` = PR author; no forbidden APIs |
| `build-and-test` | `dotnet build -warnaserror`, `dotnet format --verify-no-changes`, `dotnet test` (each test run has a time limit to catch infinite loops) |

`pr.yml` runs on `pull_request_target`, so the checks always run with the workflow and scripts taken from `main`: changing them in a PR has no effect (see "Security notes"). The guards are skipped for instructors: the repo owner (`Trimbex`) and anyone listed in the repository variable `INSTRUCTORS`. Build, format and tests always run.

Run it all locally:

```
dotnet build -warnaserror
dotnet format --verify-no-changes
dotnet test
dotnet run --project src/ClassWall.Web
```

## Instructor: repo setup (manual, once)

The repo is a **public repository on a personal account** (`Trimbex/gdg-backend-class-2026`): Pages, Actions and rulesets are free for public repos. Nothing below can be set from code; do it in the GitHub UI.

1. **Create the repo** `gdg-backend-class-2026`, public, then push this folder as its root. If you rename the repo, also change `BASE_PATH` in `.github/workflows/deploy.yml`, and the URLs in this README, `CONTRIBUTING.md` and the workflows.
2. **Pages:** Settings > Pages > Build and deployment > Source = **GitHub Actions**. First deploy runs on the first push to `main` (check the Actions tab). Settings > Environments > `github-pages` > Deployment branches = **only `main`**.
3. **Inviting students (collaborators, no tokens).** Students comment `me` on the pinned sign-up issue (#2). Then run, in Git Bash with `gh` logged in as `Trimbex`:

   ```
   bash sessions/session-05/scripts/invite-from-issue.sh
   ```

   It lists everyone who commented and is not invited yet, asks once, and invites them with write access (re-running is safe; invitations expire after 7 days). By hand: Settings > Collaborators > Add people (role Write).
4. **Merged branches:** Settings > General > Pull Requests > "Automatically delete head branches" **on**.
5. **Ruleset on `main`:** Settings > Rules > Rulesets > New branch ruleset, target `main`, enforcement **Active**:
   - Restrict deletions; **Block force pushes**
   - **Require a pull request before merging**: required approvals **0**; **Require review from Code Owners** (see `.github/CODEOWNERS`): `Trimbex` owns everything except `src/ClassWall.Core/Students/`, so a PR that changes anything outside the student folder needs you, while a student's own file needs nobody. Allowed merge method: **Squash** only.
   - **Require status checks to pass**: add `guards` and `build-and-test` (they appear in the list after the first PR run). Leave **"Require branches to be up to date" off**: each student only changes their own file, and with it on every merge would force all other open PRs to update and re-run CI
   - Do not add yourself as a bypass actor if you want the same rules as students; on a personal repo the owner can always bypass, which is handy for fixes.
6. **Actions settings:** Settings > Actions > General: Workflow permissions = **Read repository contents** (the workflows request what they need). Leave "Allow GitHub Actions to create and approve pull requests" **off**.
7. **Merge options:** Settings > General > Pull Requests: allow **Squash merging** only.
8. **Repository variable (optional):** Settings > Secrets and variables > Actions > Variables > `INSTRUCTORS` = comma-separated GitHub usernames of TAs (exempt from student guards).
9. **Labels / issue template:** the `add-me` label is created automatically on first use; nothing else to set.

### Security notes

- **Students are collaborators with write access.** They can push branches (and therefore workflow files) to the repo. The repo has no secrets, and branch workflows cannot deploy Pages (only `main` may deploy). Nobody can change `main` without a PR, green checks and, outside the student folder, your review.
- **`pr.yml` uses `pull_request_target`.** The checks always run from the workflow and scripts on `main`: a student cannot change them in their PR, and the checks start automatically on every push.
- **The PR's code is only ever read.** It is checked out with `persist-credentials: false`; the token is read-only (`contents: read`); there are no secrets and no caches in the workflow. Keep it that way: never add secrets, caches, write permissions or a step that runs the PR's own scripts with more rights to `pr.yml`.
- **CODEOWNERS protects the rest** (workflows, tests, web app, the contract, the template): changes there need your review. Keep "Require review from Code Owners" on.
- **The sign-up issue is public.** Anybody can comment `me`: the invite script shows the list before inviting, so check it, and review Settings > Collaborators now and then.

### Running the class

- Students merge their own PRs; you do not need to approve anything for a normal student PR. Watch the Pull requests tab for PRs that touch files outside the student folder (they wait for you) and for students stuck on failing checks.
- Collaborator list: Settings > Collaborators. Remove students there after the course if you wish.

### Before the session

- Check the Actions tab: `deploy.yml` green and the wall URL opens. Run `invite-from-issue.sh` so everyone who commented is invited.
- Test the whole flow once from a second account (or ask a TA): comment `me` on the sign-up issue, get invited, accept the invitation, push a branch, open a PR, confirm that `guards` and `build-and-test` start by themselves and appear as required checks, and that **Squash and merge** works when both are green.
