# Get on the class wall (Assignment 1)

**The wall is live: https://trimbex.github.io/gdg-backend-class-2026/**

Your goal: **your own box** on the wall.

![The class wall: one box per student](docs/images/wall.png)

Click a box and you get that student's page, where anyone can try their code:

![A student page: try each function](docs/images/student-page.png)

---

## Before step 1: connect Git to GitHub (once per laptop)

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

## The 7 steps

Type the commands in **Git Bash**. `<username>` = your GitHub username (without `<` `>`).

### 1. Fork

Open https://github.com/Trimbex/gdg-backend-class-2026 → click **Fork** → **Create fork**.
You now have your own copy: `github.com/<username>/gdg-backend-class-2026`.

### 2. Clone your fork and make a branch

```
git clone https://github.com/<username>/gdg-backend-class-2026.git
cd gdg-backend-class-2026
git switch -c feature/add-<username>
code .
```

<details><summary>First time using Git on this laptop?</summary>

```
git config --global user.name "Your Name"
git config --global user.email "you@example.com"
git config --global core.editor "code --wait"
```
</details>

### 3. Make your file

Your file name and class name come from your GitHub username: **capital first letter**, `-` becomes `_`.

| Username | File | Class |
|---|---|---|
| `ada-l` | `Ada_l.cs` | `class Ada_l` |
| `saif` | `Saif.cs` | `class Saif` |

```
cp src/ClassWall.Core/Students/_Template.cs src/ClassWall.Core/Students/Ada_l.cs
```

Open your file and:
1. **Rename the class**: `public class _Template` → `public class Ada_l`. ⚠️ Skip this and the build fails.
2. Fill in `Name`, `GitHubUsername` (your real username, e.g. `"ada-l"`) and `Bio`.

### 4. Write the six functions

The rules for each function are in `src/ClassWall.Core/IStudent.cs`. Stuck? `SampleAda.cs` and `SampleLinus.cs` are finished examples.

```
dotnet test                              # green = done
dotnet run --project src/ClassWall.Web   # see your box at http://localhost:5216
```

### 5. Push

```
git add src/ClassWall.Core/Students/Ada_l.cs
git commit -m "Add Ada to the class wall"
git push -u origin feature/add-<username>
```

### 6. Open a draft pull request

On your fork, click **Compare & pull request**. Check: base repository = `Trimbex/gdg-backend-class-2026`, base = `main`.
Write a short title and one sentence about your page, then choose **Create draft pull request**.

Two checks start automatically on every push: **guards** and **build-and-test**. Keep pushing fixes until both are ✅.

### 7. Click Ready for review

When both checks are ✅, click **Ready for review**. That's it: your PR is merged automatically within about 6 hours and your box appears on the wall.

---

## Also part of the assignment

- **Review one classmate:** open a PR in the [Pull requests](https://github.com/Trimbex/gdg-backend-class-2026/pulls) tab → **Files changed** → click **+** on a line → leave one kind, specific comment.
- **Submit your PR link** on Google Classroom.

## Rules

- Change **only your own file**. Anything else fails the checks.
- No files, network, `Console`, threads or `while (true)`: your code runs in other people's browsers.

## Stuck?

Start with `git status`. Most common problems:

| Problem | Fix |
|---|---|
| Build error *already contains a definition for '_Template'* | You didn't rename the class (step 3). |
| Build error *CS8981* | Class name must start with a capital letter: `Saif`, not `saif`. |
| `git push` says *Permission denied* / 403 | You cloned the class repo, not your fork: `git remote set-url origin https://github.com/<username>/gdg-backend-class-2026.git` |
| **guards** is red | Read its message: usually the file name or your username in the file. |
| **build-and-test** is red | Open **Details** and read the red step. *Build* = a compile error (the message has the line). *Test* = a function returns a wrong answer: the test name tells you which one. Fix it, then `git add`, `git commit`, `git push` again. |
| My PR isn't merged | Is it still a draft? Are both checks ✅? Then wait for the next run (every 6 hours). |

<details><summary>More fixes</summary>

| Problem | Fix |
|---|---|
| `! [rejected] ... (fetch first)` | `git pull`, then `git push` |
| Added the wrong file | `git restore --staged <file>` |
| Want the old version of a file back | `git restore <file>` (throws your edits away) |
| Typo in the last commit message (not pushed) | `git commit --amend -m "Better message"` |
| `dotnet` not found | Reopen Git Bash / VS Code; install the .NET SDK if still missing |
| Stuck in Vim | Type `:q!` and Enter, then `git config --global core.editor "code --wait"` |
</details>

Still stuck? Ask in the group chat with a screenshot of the error and of `git status`.
