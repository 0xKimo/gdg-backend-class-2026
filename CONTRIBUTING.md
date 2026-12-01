# How to get on the class wall (Assignment 1)

You will add **one file** with **your name on it** and implement six small functions. Follow the steps in order and copy the commands exactly. The flow:

- **Part 1: Set up (fork, clone, branch).** Make your own copy of the class repo and a branch to work on.
- **Part 2: Your code.** Add your file, implement the functions, open a pull request, and get merged onto the class wall.

Everything is typed in **Git Bash**: either the Git Bash app (Start menu, type `Git Bash`), or VS Code's terminal after you made Git Bash the default (`Ctrl+Shift+P` → **Select Default Profile** → **Git Bash**, then Terminal → New Terminal).
`<username>` means **your own GitHub username**: do not type the `<` and `>`.

Rules of the game:

- You change **only one file**: `src/ClassWall.Core/Students/<YourClassName>.cs`. Nothing else. (CI will reject anything else.)
- You never touch `main`. You work on **your own copy** of the repo (a *fork*), on your own branch, and open a pull request from there.
- Use your GitHub username for the file name (see "Naming" in Part 2).

---

## Part 1: Set up (fork, clone, branch)

There is nothing to sign up for. You do not edit the class repo directly: you make your **own copy** of it on GitHub (a *fork*), work on that, and then ask us to take your change (a *pull request*). This is how open-source projects work.

### 1. Fork the repo

1. Open https://github.com/Trimbex/gdg-backend-class-2026 (signed in to GitHub).
2. Click **Fork** (top right), keep the name as it is, then click **Create fork**. You land on `https://github.com/<username>/gdg-backend-class-2026`: that is **your** copy.

### 2. Clone your fork (once)

Open Git Bash, pick a folder for your projects (for example `Documents`), then clone **your fork** (check that your username is in the address, not `Trimbex`):

```
cd ~/Documents
git clone https://github.com/<username>/gdg-backend-class-2026.git
cd gdg-backend-class-2026
git status
```

`git status` says `On branch main` and `nothing to commit, working tree clean`: you are in the right place.

First time with Git on this laptop? Tell Git who you are (use the email of your GitHub account):

```
git config --global user.name "Your Name"
git config --global user.email "you@example.com"
git config --global core.editor "code --wait"
```

(The last line makes Git open VS Code instead of Vim if it ever needs a message from you.)

### 3. Create your branch

```
git switch -c feature/add-<username>
```

Example: `git switch -c feature/add-ada-l`. Check with `git branch`: the `*` marks the branch you are on, `feature/add-ada-l`. (`git status` says `On branch feature/add-ada-l`.)

---

## Part 2: Your code

Same fork, same branch. Open the project in VS Code with `code .` (from the `gdg-backend-class-2026` folder) and use the terminal inside VS Code: it starts in the right folder.

### 1. Open an issue

On GitHub open https://github.com/Trimbex/gdg-backend-class-2026/issues/new/choose (the **class** repo, not your fork; anyone can open an issue there), choose **Add me to the class wall**, fill the form, click **Create**.
Write down the issue number (the `#12` in the title). You need it in step 7.

### 2. Naming (read once)

| Your GitHub username | Class name = file name | File |
|---|---|---|
| `ada-l` | `Ada_l` | `Ada_l.cs` |
| `saif` | `Saif` | `Saif.cs` |
| `9lives` | `U9lives` | `U9lives.cs` |

Rules: start with a **capital letter** (the rest can be any case), replace each `-` with `_`, and if the name starts with a digit put a `U` in front.
Inside the file, `GitHubUsername` must still be your real username (`"ada-l"`).

> ⚠️ **Two names must match: the file name AND the class name inside the file.**
> When you copy the template, the class inside is still called `_Template`. You must rename it.
> - Forgot to rename? **The build fails** with *"already contains a definition for '_Template'"* (now there are two classes with that name).
> - Class name all lowercase (`class saif`)? **The build fails** too: C# warns about lowercase class names, and CI treats warnings as errors.
> - File name and class name different (`Saif.cs` with `class Ada_l`)? The **guards** check fails and tells you the expected name.

### 3. Copy the template

Copy `_Template.cs` to a new file named after you. Example for `ada-l` (use YOUR class name):

```
cp src/ClassWall.Core/Students/_Template.cs src/ClassWall.Core/Students/Ada_l.cs
```

Open your new file in VS Code and:

1. **Rename the class** (do not skip this, see the warning in "Naming"): change `public class _Template : IStudent` to `public class Ada_l : IStudent` (your class name, exactly your file name without `.cs`).
2. Fill in the three lines at the top: `Name`, `GitHubUsername`, `Bio` (140 characters at most).

```csharp
public string Name => "Ada Lovelace";
public string GitHubUsername => "ada-l";
public string Bio => "I love numbers and I am learning C#.";
```

### 4. Implement the six functions

Implement the six functions one at a time. The rules for each one are written in `src/ClassWall.Core/IStudent.cs` (open it and read the comments) and the instructor samples `SampleAda.cs` and `SampleLinus.cs` show finished code.

Loop for each function:

```
dotnet test
```

Fix, test again. The profile tests (Name, Bio, GitHubUsername) should pass from the start; the function tests are red until you implement the functions.

Do not use files, the network, `Console`, threads or `while (true)`: your code runs in other people's browsers, and CI rejects it.

### 5. See your page on your computer

```
dotnet run --project src/ClassWall.Web
```

Your browser opens http://localhost:5216: you should see your box on the wall. Click it and try your functions. Stop the server with `Ctrl+C` in the terminal.

Run the tests and the formatter:

```
dotnet test
dotnet format
```

`dotnet format` tidies your spacing automatically. Run it before every commit.

### 6. Commit and push

```
git status
git add src/ClassWall.Core/Students/Ada_l.cs
git commit -m "Add Ada to the class wall"
git push -u origin feature/add-<username>
```

(Use your own file name.) `git status` before `git add` is a habit: it must show only your file. `origin` is **your fork**, so this pushes to your copy on GitHub. The first push may open a browser window to sign in to GitHub: do it, no password typing in the terminal. After the first push, plain `git push` is enough.

Push as often as you like, for example after each function: your PR updates by itself.

### 7. Open a draft pull request

1. Open **your fork** on GitHub and click **Compare & pull request** (the yellow banner), or open the link that `git push` printed (`Create a pull request for ...`).
2. Check the top of the page: **base repository** must be `Trimbex/gdg-backend-class-2026` and **base** must be `main`. The right side shows your fork and your branch `feature/add-<username>`.
3. Title: `Add <your name>`.
4. In the description, next to **Closes #**, type your issue number: `Closes #12`. This links the PR to your issue and closes the issue when the PR is merged.
5. Click the small arrow next to the green button and choose **Create draft pull request**, then click it.

### 8. Watch the checks

On your PR page, scroll down to the checks. They start **by themselves** after every push and take a minute or two (nothing to click, nothing to wait for). `dotnet test` on your computer tells you the same thing sooner. You need **both green**:

- guards: only your file, your username, no forbidden code
- build-and-test: build, format check and all the tests

If a check is red, read its message: it says exactly what to fix (see the table at the end). Fix it, commit, `git push`, and keep pushing until both are green.

### 9. Click Ready for review

When **all your tests pass on your computer** (`dotnet test` and `dotnet format --verify-no-changes`), push, and then tell us you are done:

1. On your PR page wait until **both checks are green**: `guards` and `build-and-test`. (They start by themselves after every push.)
2. Click **Ready for review**. That is your "I'm done" click. A draft PR is never merged.
3. Nothing else to click: you do not merge your own PR (you have no write access to the class repo; that is normal in open source). An automatic job, **Merge ready PRs**, merges it for you within about 6 hours (it runs around 00:17, 06:17, 12:17 and 18:17 UTC and can start a few minutes late). It merges your PR only if it is not a draft, both checks are green on your latest commit, and it changes only your own file. If you push again after clicking Ready for review, it merges once the checks are green again.
4. A few minutes after the merge your box is on the wall (link in the README).
5. Do the review below for **one classmate's PR**: that is part of the assignment. It does not block your merge.
6. Submit the link of your PR on Google Classroom.

### Review a classmate's PR

1. Open the **Pull requests** tab of the class repo (https://github.com/Trimbex/gdg-backend-class-2026/pulls) and pick a PR that has no review yet (preferably one that is **Ready for review**).
2. Click **Files changed**. Read their code. Hover on a line, click the blue **+**, and write a comment: specific and kind ("this loop could use `foreach`, want to try?"). Ask questions; do not just say "wrong".
3. Click **Review changes** (top right), write one sentence, choose **Comment**, then **Submit review**.

---

## Stuck? Read this first

Always start with:

```
git status
```

| What you see | What to do |
|---|---|
| `git push` fails with error 403 or `Permission to Trimbex/gdg-backend-class-2026.git denied to <you>` | You cloned the **class repo** instead of your fork, so `origin` points to the wrong place. Fix it: `git remote set-url origin https://github.com/<username>/gdg-backend-class-2026.git` (check with `git remote -v`), then `git push -u origin feature/add-<username>` again. |
| My PR is not merged yet | Is it still a **draft**? Click **Ready for review**. Are **both checks** (`guards` and `build-and-test`) green on your latest commit? Then wait for the next run of the automatic merge (every 6 hours). Still nothing after that? Ask an instructor. |
| `! [rejected] ... (fetch first)` when pushing | The branch on GitHub has something your computer does not. Run `git pull`, then `git push` again. |
| You added the wrong file | `git restore --staged <file>` (it stays on your disk, just not staged). |
| You changed a file and want the old version back | `git restore <file>` (this throws your edits away, be sure). |
| Typo in your last commit message (not pushed yet) | `git commit --amend -m "Better message"` |
| **guards** red: "must change exactly ONE file" | Your PR contains other files. `git status`, then `git restore` them, or ask an instructor. |
| **build-and-test** red on "Format check" | Run `dotnet format`, then commit and push the result. |
| **build-and-test** red on "Build" | Read the error: it names the file and line. Warnings count as errors in CI. |
| Build error: *already contains a definition for '_Template'* | You copied the template but did not rename the class. Change `class _Template` to your class name (= your file name). |
| Build error/warning *CS8981* (lowercase type name) | Start your class name (and file name) with a capital letter: `Saif`, not `saif`. |
| `dotnet` command not found | Close and reopen VS Code / Git Bash. Still failing: install the .NET SDK. |
| Git opened a strange editor (Vim) and you are stuck | Type `:q!` and press Enter. Then run `git config --global core.editor "code --wait"`. |

Still stuck? Ask in the group chat with a screenshot of the terminal **and** the output of `git status`.
