# CSCS Course Work

Starter files for *Computer Science in C#*. Your own private copy of this repository holds all of your labs and projects.

| Folder | What it holds |
| --- | --- |
| `labs/` | Lab files, one folder per chapter |
| `store/` | The Thistlewood online store project |

More folders are added as the course needs them.

## Set up your copy, once

You need Git, the .NET 10 SDK, and VS Code.

1. On GitHub, create a **private** repository named `cscs`. Leave the README, .gitignore, and license options off, so that it starts empty.
2. Copy the starter files to your computer:

   ```bash
   git clone https://github.com/tychen742/cscs-starters.git cscs
   ```

   ```bash
   cd cscs
   ```

3. Name the course copy `upstream`:

   ```bash
   git remote rename origin upstream
   ```

4. Add your own repository as `origin`. Replace `YOU` with your GitHub username:

   ```bash
   git remote add origin https://github.com/YOU/cscs.git
   ```

5. Send the files to your repository:

   ```bash
   git push -u origin main
   ```

Reload your repository on GitHub. It should show the folders above and the word **Private** beside its name.

## Save your work

```bash
git add .
```

```bash
git commit -m "Describe what you changed"
```

```bash
git push
```

## Get new course files

Commit your own work first. Then download and merge the new files, and push them to your repository:

```bash
git pull --no-rebase --no-edit upstream main
```

```bash
git push
```

## Keep it private

This repository will contain your lab answers, so keep it private for the whole course and afterward. To show a finished project, copy only that project's folder into a new public repository after grades are posted.

Never commit passwords, keys, or personal information, even to a private repository.
