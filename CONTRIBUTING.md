# How to get on the class wall

You will add **one file** with **your name on it**. Follow the steps in order and copy the commands exactly.
Everything is typed in **Git Bash**: either the Git Bash app (Start menu, type `Git Bash`), or VS Code's terminal after you made Git Bash the default (`Ctrl+Shift+P` → **Select Default Profile** → **Git Bash**, then Terminal → New Terminal).
`<username>` means **your own GitHub username**: do not type the `<` and `>`.

Rules of the game:

- You change **only one file**: `src/ClassWall.Core/Students/<YourClassName>.cs`. Nothing else. (CI will reject anything else.)
- You never touch `main`. You work on **your own branch** of the class repo and open a pull request from it.
- Use your GitHub username for the file name (see "Naming" below).

## Naming (read once)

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

---

## Part 1: in the lab (35 minutes)

### 0. Join the repo (once)

You get **write access** to the class repo, so you can push your own branch. It takes about a minute and works by itself:

1. Open the sign-up issue https://github.com/Trimbex/gdg-backend-class-2026/issues/2 (signed in to GitHub).
2. Write a comment with the **class code** (it is on Google Classroom) and click **Comment**.
3. Wait about a minute: a bot replies with a link. Open https://github.com/Trimbex/gdg-backend-class-2026/invitations and click **Accept**. The invitation is valid for 7 days; if it expired, comment the code again.

The bot never edits or deletes comments. Nobody else needs to do anything for you.

### 1. Clone the class repo (once)

Pick a folder for your projects (for example `Documents`), then clone the **class repo**:

```
cd ~/Documents
git clone https://github.com/Trimbex/gdg-backend-class-2026.git
cd gdg-backend-class-2026
code .
```

`code .` opens the project in VS Code. Open a new terminal inside VS Code (Terminal menu, New Terminal): it starts in the right folder.

First time with Git on this laptop? Tell Git who you are (use the email of your GitHub account):

```
git config --global user.name "Your Name"
git config --global user.email "you@example.com"
git config --global core.editor "code --wait"
```

(The last line makes Git open VS Code instead of Vim if it ever needs a message from you.)

### 2. Create your branch

```
git switch -c feature/add-<username>
```

Example: `git switch -c feature/add-ada-l`. Check with `git status`: the first line says `On branch feature/add-ada-l`.

### 3. Open an issue

On GitHub open https://github.com/Trimbex/gdg-backend-class-2026/issues/new/choose (the class repo), choose **Add me to the class wall**, fill the form, click **Create**. (This is your own issue; the sign-up issue from step 0 is only for joining.)
Write down the issue number (the `#12` in the title). You need it in step 7.

### 4. Copy the template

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

Leave the six functions alone for now: that is your homework.

### 5. See your page on your computer

```
dotnet run --project src/ClassWall.Web
```

Your browser opens http://localhost:5216: you should see your box on the wall. Click it. The function cards show "Not implemented yet": correct, for now.
Stop the server with `Ctrl+C` in the terminal.

Run the tests and the formatter:

```
dotnet test
dotnet format
```

The profile tests (Name, Bio, GitHubUsername) should pass and the function tests should fail. That red is expected.
`dotnet format` tidies your spacing automatically. Run it before every commit.

### 6. Commit and push

```
git status
git add src/ClassWall.Core/Students/Ada_l.cs
git commit -m "Add Ada to the class wall"
git push -u origin feature/add-<username>
```

`git status` before `git add` is a habit: it must show only your file. This pushes your branch to the class repo on GitHub (it works only after you accepted the invitation in step 0). The first push may open a browser window to sign in to GitHub: do it, no password typing in the terminal.

### 7. Open a draft pull request

1. Open the link that `git push` printed (`Create a pull request for ...`), or go to https://github.com/Trimbex/gdg-backend-class-2026/pulls and click **New pull request**, then pick your branch.
2. Check the top of the page: **base** must be `main` and **compare** must be your branch `feature/add-<username>`.
3. Title: `Add <your name>`.
4. In the description, next to **Closes #**, type your issue number: `Closes #12`. This links the PR to your issue and closes the issue when the PR is merged.
5. Click the small arrow next to the green button and choose **Create draft pull request**, then click it.

### 8. Watch the checks

On your PR page, scroll down to the checks. They start **by themselves** after every push and take a minute or two (nothing to click, nothing to wait for). Expected for now:

- guards: green (only your file, your username, no forbidden code)
- build-and-test: red, because the tests for the six functions fail. That is your homework.

If **guards** is red, read its message: it says exactly what to fix (usually the file name or the username).

---

## Part 2: at home (Assignment 1)

Same branch, same file. Implement the six functions one at a time. The rules for each one are written in `src/ClassWall.Core/IStudent.cs` (open it and read the comments) and the instructor samples `SampleAda.cs` and `SampleLinus.cs` show finished code.

Loop for each function:

```
dotnet test
```

Fix, test again. When something more is green:

```
dotnet format
git add src/ClassWall.Core/Students/Ada_l.cs
git commit -m "Implement GradeFor"
git push
```

(Use your own file name. After the first push, plain `git push` is enough.) Push as often as you like: your PR updates by itself.

The checks run again by themselves after every push (a minute or two), and `dotnet test` on your computer tells you the same thing sooner.

Do not use files, the network, `Console`, threads or `while (true)`: your code runs in other people's browsers, and CI rejects it.

When **all your tests pass on your computer** (`dotnet test` and `dotnet format --verify-no-changes`), push, and then merge your own PR:

1. On your PR page wait until **both checks are green**: `guards` and `build-and-test`. (They start by themselves after every push.)
2. Click **Ready for review** (a draft PR cannot be merged).
3. No approval is needed. Click **Squash and merge**, then **Confirm squash and merge**. You merge it yourself (your branch is deleted automatically afterwards).
4. Wait about 2 minutes: your box is on the wall (link in the README).
5. Do the review below for **one classmate's PR**: that is part of the assignment. It does not block your merge.

### Review a classmate's PR

1. Open the **Pull requests** tab of the class repo (https://github.com/Trimbex/gdg-backend-class-2026/pulls) and pick a PR that is **Ready for review** and has no review yet.
2. Click **Files changed**. Read their code. Hover on a line, click the blue **+**, and write a comment: specific and kind ("this loop could use `foreach`, want to try?"). Ask questions; do not just say "wrong".
3. Click **Review changes** (top right), write one sentence, choose **Comment** (or **Approve** if it is all good), then **Submit review**.

---

## Stuck? Read this first

Always start with:

```
git status
```

| What you see | What to do |
|---|---|
| `git push` fails with error 403 or `Permission to Trimbex/gdg-backend-class-2026.git denied to <you>` | You have not accepted the invitation yet. Open https://github.com/Trimbex/gdg-backend-class-2026/invitations and click **Accept**, then `git push -u origin feature/add-<username>` again. No invitation there? Comment the class code on the sign-up issue (step 0). |
| The bot says the code is wrong | Check the class code on Google Classroom and comment it again (exactly as written). |
| The **Squash and merge** button is grey | Wait until **both checks** (`guards` and `build-and-test`) are green, and make sure the PR is not a draft (click **Ready for review**). |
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
