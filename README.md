# GDG Backend Class Wall

A tiny website built by a class. Every student of the GDG on Campus Canadian International College **Backend Track (2026)** adds one C# file. The site shows a box per student; click a box to meet them, try their functions and read their code.

**The wall:** https://trimbex.github.io/gdg-backend-class-2026/

(Session 5, Git & GitHub: this repo is how you practice forks, branches, pull requests, code review and CI the way open-source projects do it. No sign-up and no invitation: you fork the repo, push to your fork and open a pull request.)

## How it works

```
src/ClassWall.Core/            IStudent.cs (the contract), StudentRegistry.cs (finds students automatically)
src/ClassWall.Core/Students/   _Template.cs, <YourName>.cs   <- the ONLY place students write
src/ClassWall.Web/             the website (Blazor WebAssembly, static); students never touch it
tests/ClassWall.Tests/         xUnit tests that run against every student
.github/workflows/             pr.yml (checks every PR), merge-ready.yml (merges finished PRs), deploy.yml (publishes the wall)
```

- Each student implements `IStudent`: a profile (`Name`, `GitHubUsername`, `Bio`) and six small functions (`Greet`, `GradeFor`, `FizzBuzz`, `CountVowels`, `WordCount`, `EvenSorted`). The exact behavior of each function is written in the comments of `IStudent.cs`.
- Students are found automatically (the app looks for every class that implements `IStudent`), so there is no shared list to edit and no merge conflicts.
- Classes whose name starts with `_` (the template) are not students. `SampleAda` and `SampleLinus` are instructor examples.

## How to contribute

Read **[CONTRIBUTING.md](CONTRIBUTING.md)**: it has every command, copy-paste ready.

## Rules

1. **Fork** this repo (keep the name), clone **your fork**, work on your branch `feature/add-<username>` and open a pull request from your fork into `main` of this repo. Nothing to sign up for.
2. One pull request changes **one file**: `src/ClassWall.Core/Students/<YourName>.cs`.
3. The class name and file name come from your GitHub username, and `GitHubUsername` in the file must be yours.
4. No files, network, `Console`, threads or `while (true)` in your code (it runs in visitors' browsers).
5. Open the PR as a **draft**. The checks `guards` and `build-and-test` start by themselves on every push (a minute or two). Push as often as you like; test locally with `dotnet test` for faster feedback.
6. When all functions are done and both checks are green, click **Ready for review**: that is your "I'm done" click. An automatic job merges ready PRs about every 6 hours (see below), and your box appears on the wall a few minutes later. You never click Merge: you have no write access to this repo, as in any open-source project.
7. Be kind in reviews: specific, helpful, questions instead of orders. Reviewing one classmate's PR is part of the assignment (it does not block anyone's merge).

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

## Merging ready PRs (`merge-ready.yml`)

The workflow **Merge ready PRs** runs on a schedule and merges every student PR that is finished. It merges a PR only if **all** of these are true:

- the PR is **not a draft** (the student clicked **Ready for review**),
- both checks, `guards` and `build-and-test`, are **green on the PR's latest commit**,
- the PR changes **exactly one file**, and it is a student file: `src/ClassWall.Core/Students/<Name>.cs` (added or modified; not `_Template.cs`, not `Sample*.cs`). The job checks this itself through the GitHub API; it does not rely only on CI.

Everything else is skipped and looked at again at the next run. Draft PRs are never merged. Merges are **squash** merges, pinned to the commit that was checked (`--match-head-commit`), so a push in the last second is not merged by accident. If a student pushes again after clicking Ready for review, the PR is merged once the checks are green again. After at least one merge, the job starts **Deploy class wall** itself, so the wall updates a few minutes later.

- **Schedule:** every 6 hours at 00:17, 06:17, 12:17 and 18:17 UTC (GitHub may start it a few minutes late). To change it, edit the `cron` line in `.github/workflows/merge-ready.yml` (for example `"17 * * * *"` = every hour at minute 17; scheduled workflows run at most every 5 minutes, and only from the default branch).
- **Run it now:** Actions tab > **Merge ready PRs** > **Run workflow**. Handy during the lab or before a deadline.
- **By hand:** you can always merge or close any PR yourself on its page (as owner you can bypass the ruleset).
- **PRs outside the student folder** (workflows, tests, web app, template) are never merged by this job: you review and merge them yourself.

## Instructor: repo setup (manual, once)

The repo is a **public repository on a personal account** (`Trimbex/gdg-backend-class-2026`): Pages, Actions and rulesets are free for public repos. Nothing below can be set from code; do it in the GitHub UI. **There are no collaborators**: students work from forks, so nobody needs to be invited.

1. **Create the repo** `gdg-backend-class-2026`, public, then push this folder as its root. If you rename the repo, also change `BASE_PATH` in `.github/workflows/deploy.yml`, and the URLs in this README, `CONTRIBUTING.md` and the workflows.
2. **Pages:** Settings > Pages > Build and deployment > Source = **GitHub Actions**. First deploy runs on the first push to `main` (check the Actions tab). Settings > Environments > `github-pages` > Deployment branches = **only `main`**: Pages deploys only from `main`.
3. **Ruleset on `main`:** Settings > Rules > Rulesets > New branch ruleset, target `main`, enforcement **Active**:
   - Restrict deletions; **Block force pushes**
   - **Require a pull request before merging**: required approvals **0**; **Require review from Code Owners** (see `.github/CODEOWNERS`): `Trimbex` owns everything except `src/ClassWall.Core/Students/`, so a PR that changes anything outside the student folder needs you, while a student's own file needs nobody. Allowed merge method: **Squash** only.
   - **Require status checks to pass**: add `guards` and `build-and-test` (they appear in the list after the first PR run). Leave **"Require branches to be up to date" off**: each student only changes their own file, and with it on every merge would force all other open PRs to update and re-run CI
   - Do not add yourself as a bypass actor if you want the same rules as students; on a personal repo the owner can always bypass, which is handy for fixes.
4. **Merge options:** Settings > General > Pull Requests: allow **Squash merging** only. Optionally turn **Automatically delete head branches** on (it only matters for branches in this repo; student branches live in their forks).
5. **Actions settings:** Settings > Actions > General:
   - Workflow permissions = **Read repository contents** (each workflow requests what it needs: `merge-ready.yml` asks for `contents`, `pull-requests` and `actions` write).
   - Fork pull request workflows: no approval click is needed for `pr.yml`, because it runs from `main` with `pull_request_target`. Leave "Allow GitHub Actions to create and approve pull requests" **off**.
6. **Repository variable (optional):** Settings > Secrets and variables > Actions > Variables > `INSTRUCTORS` = comma-separated GitHub usernames of TAs (exempt from student guards).
7. **Labels / issue template:** the `add-me` label is created automatically on first use; nothing else to set. Students open their own issue with the **Add me to the class wall** form; anyone can open issues in a public repo.

### Security notes

- **Students have no access to this repo.** They are not collaborators: they work in their own forks, so they cannot push branches or workflow files here. The repo has no secrets. Nobody can change `main` without a PR, green checks and, outside the student folder, your review.
- **`pr.yml` uses `pull_request_target`.** The checks always run from the workflow and scripts on `main`: a student cannot change them in their PR, and the checks start automatically on every push from a fork.
- **The fork's code is only ever read.** It is checked out with `persist-credentials: false`; the token is read-only (`contents: read`); there are no secrets and no caches in the workflow. Keep it that way: never add secrets, caches, write permissions or a step that runs the PR's own code with more rights to `pr.yml`.
- **The merge job does not trust CI alone.** `merge-ready.yml` runs from `main` and reads the PR only through the GitHub API: it lists the changed files itself, requires exactly one student file, reads the check results of the latest commit, and merges with `--match-head-commit`. It never checks out or runs the PR's code.
- **Workflow merges do not trigger other workflows.** A merge made with the workflow's `GITHUB_TOKEN` does not fire the `push` trigger of `deploy.yml`, so the merge job starts the deploy itself (`gh workflow run deploy.yml`; this is why it has `actions: write`).
- **CODEOWNERS protects the rest** (workflows, tests, web app, the contract, the template): changes there need your review. Keep "Require review from Code Owners" on.

### Running the class

- Students do not merge anything: when they click **Ready for review**, the scheduled job merges them. You do not need to approve anything for a normal student PR. To merge right away, run **Merge ready PRs** from the Actions tab.
- Watch the Pull requests tab for PRs that touch files outside the student folder (they wait for you) and for students stuck on failing checks.

### Before the session

- Check the Actions tab: `deploy.yml` and `merge-ready.yml` are listed, and the wall URL opens.
- Test the whole flow once from a second account (or ask a TA): fork, clone the fork, push a branch, open a draft PR into this repo, confirm that `guards` and `build-and-test` start by themselves and appear as required checks, click **Ready for review**, then run **Merge ready PRs** from the Actions tab and confirm the PR is merged and the wall updates.
