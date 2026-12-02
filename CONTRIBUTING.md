# Get on the class wall (Assignment 1)

**The wall is live: https://trimbex.github.io/gdg-backend-class-2026/**

Your goal: **your own box** on the wall.

![The class wall: one box per student](docs/images/wall.png)

Click a box and you get that student's page, where anyone can try their code:

![A student page: try each function](docs/images/student-page.png)

---

## The big picture (read this first, 1 minute)

You will do what developers do on a real team:

```
Trimbex/gdg-backend-class-2026   ← the class repo. You can READ it, but you can't write to it.
        │  1. Fork
        ▼
<you>/gdg-backend-class-2026     ← your own copy on GitHub. You CAN write here.
        │  2. Clone
        ▼
your laptop                      ← work here, on your own branch
        │  5. Push
        ▼
your copy on GitHub
        │  6. Pull request  ("please add my change to the class repo")
        ▼
Trimbex/gdg-backend-class-2026   ← checks run, then a bot merges it, and your box appears
```

---

## Before step 1: connect Git to GitHub (once per laptop)

**Why:** Git needs to know who you are (it stamps your name on every commit), and GitHub needs to know it's really you before it accepts your push.
Skip this if you did it in class (lab step 0). Type the commands in **Git Bash**.

1. Have a free account on https://github.com. Remember the email you signed up with.
2. Tell Git who you are (use the **same email as your GitHub account**; these commands print nothing):
   ```
   git config --global user.name "Your Name"
   git config --global user.email "you@example.com"
   ```
3. Sign in to GitHub from Git:
   ```
   git credential-manager github login
   ```
   A window opens: choose **Sign in with your browser**, then click **Authorize** in the browser.
4. Check it worked. This prints your GitHub username:
   ```
   git credential-manager github list
   ```

**What each part means:**
- `git config` = change a Git setting. `--global` = apply it to **every** project on this laptop, so you only do it once. `user.name` and `user.email` are the settings; the text in quotes is the value.
- `git credential-manager` = the helper that stores your GitHub login. `github login` = sign in. `github list` = show who is signed in.

---

## The 7 steps

Type the commands in **Git Bash**. `<username>` = your GitHub username, without the `<` `>`.

### 1. Fork

**What:** make your own copy of the class repo on GitHub.
**Why:** you are not allowed to change the class repo directly (nobody is, except the instructors). A fork is your own copy, where you are allowed to change anything.

Open https://github.com/Trimbex/gdg-backend-class-2026 → click **Fork** → **Create fork**.
✅ You should now be on `github.com/<username>/gdg-backend-class-2026`.

### 2. Clone your fork and make a branch

**What:** download your fork to your laptop, then start a new branch.
**Why clone:** the code has to be on your laptop so you can edit and test it.

```
git clone https://github.com/<username>/gdg-backend-class-2026.git
cd gdg-backend-class-2026
```

- `git clone <url>` = download a copy of that repository from GitHub into a new folder on your laptop.
- `cd <folder>` = "change directory": go into that folder. Every later command must run inside it.

**Why a branch?** A branch is a separate line of work that holds only *this* change.
- `main` stays clean and always works. Your half-finished work never touches it.
- Your pull request is built from the branch: "please merge my branch into `main`". Without a branch there is nothing to compare, so there is nothing to review.
- If you mess up, you throw the branch away and start again, and `main` is untouched.
- Real teams never commit straight to `main`. Every change gets its own branch.

The name is up to you; the class convention is `feature/add-<username>` (what you are doing: add yourself).

```
git switch -c feature/add-<username>
code .
```

- `git switch <name>` = move onto a branch that already exists. `-c` means *create*: with it, `switch` makes the branch **and** moves you onto it (if the name already exists you get an error).
- `code .` = open VS Code. The `.` means "this folder" (the one you are in).

> **Seen `git checkout -b` in a tutorial?** It does exactly the same thing: `git switch -c feature/add-<username>` ≡ `git checkout -b feature/add-<username>`. Either one works. We use `switch` because `checkout` does several unrelated jobs, while `switch` only changes branches.

✅ `git status` says `On branch feature/add-<username>`.

### 3. Make your file

**What:** create your own file by copying the template.
**Why:** each student owns exactly one file, so nobody can break anybody else's work. The checks reject a PR that touches anything else.

Your file name and class name come from your GitHub username: **capital first letter**, `-` becomes `_`.

| Username | File | Class |
|---|---|---|
| `ada-l` | `Ada_l.cs` | `class Ada_l` |
| `saif` | `Saif.cs` | `class Saif` |

```
cp src/ClassWall.Core/Students/_Template.cs src/ClassWall.Core/Students/Ada_l.cs
```

`cp <from> <to>` = copy a file. The first path is the template, the second is the **new file you are creating** (use your own name there).

Open your new file and:
1. **Rename the class**: `public class _Template` → `public class Ada_l`. ⚠️ Skip this and the build fails (two classes with the same name).
2. Fill in `Name`, `GitHubUsername` (your real username, e.g. `"ada-l"`) and `Bio`.

### 4. Write the six functions

**What:** replace each `throw new NotImplementedException();` with real code.
**Why:** these six functions are what visitors run on your page. They use what you learned in sessions 2–4.

The rules for each function are in `src/ClassWall.Core/IStudent.cs`. Stuck? `SampleAda.cs` and `SampleLinus.cs` are finished examples.

```
dotnet test                              # green = all six work
dotnet run --project src/ClassWall.Web   # see your box at http://localhost:5216
```

- `dotnet test` = run the project's tests. Each test calls your functions and compares the answer with the expected one.
- `dotnet run` = start the program. `--project <path>` = which project to start (here, the website). Press **Ctrl + C** in the terminal to stop it.

✅ `dotnet test` ends with `Passed!`.

### 5. Push

**What:** save your work as a commit, then upload it to your fork.
**Why:** a commit is a snapshot of your file (you will also hear "revision" or just "commit"). Push copies it from your laptop to your fork on GitHub, which is where the pull request will read it from.

```
git add src/ClassWall.Core/Students/<YourFile>.cs
git commit -m "Add <YourName> to the class wall"
git push -u origin feature/add-<username>
```

- `<YourFile>` = the file from step 3 (for `ada-l` that is `Ada_l`). `<YourName>` = your first name.
- `git add` = put this file in the **staging area** (also called the **index**, or "staged"): the waiting room for the next snapshot. Add only your own file.
- `git commit -m "text"` = take the snapshot of everything in the staging area. `-m` means *message*: the short note describing the change. (Without `-m`, Git opens a text editor and waits.)
- `git push -u origin <branch>` = upload your branch to your fork. `origin` is just the nickname Git gives the **remote** (the copy on GitHub). `-u` (short for `--set-upstream`) = remember that this local branch belongs to that remote one, so next time `git push` alone is enough. `push` = upload your commits.

**Same thing, different names** (so tutorials don't confuse you):

| We say | You may also see |
|---|---|
| staging area | index, "staged" |
| commit | snapshot, revision |
| remote / `origin` | the GitHub copy, upstream (for the class repo) |
| pull request (PR) | merge request (GitLab calls it that) |
| `git switch -c` | `git checkout -b` |
| `git restore` | `git checkout -- <file>` (older Git) |

✅ Push prints a link like `Create a pull request for 'feature/add-<username>'`.

### 6. Open a draft pull request

**What:** ask for your branch to be merged into the class repo.
**Why:** a pull request (PR) is how every team proposes a change: it shows what changed, runs automatic checks, and lets others comment before anything is merged.
**Why a *draft*:** a draft says "work in progress". The checks run, but nothing can be merged yet, so you can fix mistakes safely.

On your fork's page click **Compare & pull request**.
Check: base repository = `Trimbex/gdg-backend-class-2026`, base = `main`, compare = your branch.
Write a short title and one sentence about your page. Create it as a **draft**: if the green button says **Create pull request**, click the **▾** next to it and choose **Create draft pull request**. If it already says **Draft pull request**, just click it.
GitHub pre-fills a short checklist in the description. Tick what applies and leave the rest.

Two checks start automatically on every push:
- **guards**: did you change only your own file, and does the file name match your username?
- **build-and-test**: does the code compile, and do all the tests pass?

Wait about a minute. If one is ❌, click **Details**, read the red step, fix it, then `git add`, `git commit`, `git push` again. The PR updates by itself.
✅ Both checks are green.

### 7. Click Ready for review

**What:** turn the draft into a real PR.
**Why:** this tells the merge bot "I'm finished". It only merges PRs that are not drafts and have two green checks.

On the PR page scroll down to the grey box at the bottom (above the comment box) and click **Ready for review**. That's it: your PR is merged automatically within about 6 hours, the wall rebuilds, and your box appears.

---

## Also part of the assignment

- **Review one classmate:** open a PR in the [Pull requests](https://github.com/Trimbex/gdg-backend-class-2026/pulls) tab → **Files changed** → click **+** on a line → leave one kind, specific comment.
- **Submit your PR link** on Google Classroom.

## Rules

- Change **only your own file**. Anything else fails the checks.
- No files, network, `Console`, threads or `while (true)`: your code runs in other people's browsers.

## Flags and words used above

| Word | Meaning |
|---|---|
| `--global` | Apply the setting to the whole laptop, not just one project. |
| `-c` (in `git switch -c`) | **c**reate the branch, then move onto it. |
| `-m` | The commit **m**essage, written inline. |
| `-u` | Remember the remote branch for this local branch (`--set-upstream`). |
| `--staged` | Talk about the staging area instead of your working files. |
| `--amend` | Change the **last** commit instead of making a new one. |
| `--project` | Choose which project `dotnet run` starts. |
| `--wait` | The terminal waits until you close the file in VS Code. |
| `.` | "This folder." `..` = the folder above. |
| `<angle brackets>` | A placeholder: replace it with your own value, without the `<` `>`. |

## Stuck?

Start with `git status`. Most common problems:

| Problem | Fix |
|---|---|
| Build error *already contains a definition for '_Template'* | You didn't rename the class (step 3). |
| Build error *CS8981* | Class name must start with a capital letter: `Saif`, not `saif`. |
| `git push` says *Permission denied* / 403 | You cloned the class repo, not your fork: `git remote set-url origin https://github.com/<username>/gdg-backend-class-2026.git` (changes where `origin` points: back to your fork) |
| `git push` says *could not read Password* | Git doesn't have your GitHub login yet. Run the sign-in step again (Windows: `git credential-manager github login`; Mac: `gh auth login` then `gh auth setup-git`). |
| The checks say *Startup failure* and no steps run | Not your fault: tell an instructor. |
| **guards** is red | Read its message: usually the file name or your username in the file. |
| **build-and-test** is red | Open **Details** and read the red step. *Build* = a compile error (the message has the line). *Test* = a function returns a wrong answer: the test name tells you which one. Fix it, then `git add`, `git commit`, `git push` again. |
| My PR isn't merged | Is it still a draft? Are both checks ✅? Then wait for the next run (every 6 hours). |

<details><summary>More fixes</summary>

| Problem | Fix |
|---|---|
| `! [rejected] ... (fetch first)` | `git pull` (download the new commits and merge them into yours), then `git push` |
| Added the wrong file | `git restore --staged <file>` (un-stage it: take it back out of the staging area; your edits stay) |
| Want the old version of a file back | `git restore <file>` (throws your edits away) |
| Typo in the last commit message (not pushed) | `git commit --amend -m "Better message"` (`--amend` replaces the last commit; `-m` is the new message) |
| `dotnet` not found | Reopen Git Bash / VS Code; install the .NET SDK if still missing |
| Stuck in Vim | Type `:q!` and Enter, then `git config --global core.editor "code --wait"` (makes Git use VS Code as its editor; `--wait` = Git waits until you close the file) |
</details>

Still stuck? Ask in the group chat with a screenshot of the error and of `git status`.
