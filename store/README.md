# Thistlewood Online Store

A course project for Computer Science in C#. You build the code behind an online store for Thistlewood Home and Hardware, a fictional home-improvement retailer. The web pages are already written. Your code makes them work, one milestone at a time.

All data is synthetic. The store takes no payments and collects no personal information.

## How the project is organized

```text
src/Store.Core/      your code: the library the website calls
  Contracts/         interfaces from your instructor (do not change)
  Review/            M0-M1: static methods (Chapters 1-9)
  Models/            M2 and later: classes such as Product
  Services/          M2 and later: the catalog and other services
src/Store.Web/       the website (provided; you do not need to change it)
tests/               visible tests for each milestone, plus your own
data/items.txt       the Thistlewood item file (6,000 items)
deploy/              server files for M5
MILESTONES           the milestones GitHub Actions tests before deploying
NOTES.md             your notes for each milestone
```

Each method you write starts as `throw new NotImplementedException("M0: ...")`. Replace that line with your code. Do not change method names, parameters, or return types: the website and the tests call them.

## Work in VS Code

1. Install the .NET 10 SDK and VS Code with the C# Dev Kit extension (VS Code suggests it when you open the folder).
2. Open your `cscs` folder in VS Code, then open a terminal in the `store` folder.
3. Run the website:

   ```bash
   dotnet run --project src/Store.Web
   ```

   Open http://localhost:5080. The **Status** page shows which milestones are built. Pages for unbuilt milestones say "Milestone N is not built yet" instead of crashing.

4. Run the tests for one milestone:

   ```bash
   dotnet test --filter Milestone=M0
   ```

   or all tests with `dotnet test`. You can also use the Testing panel in VS Code.

If .NET will not install on your computer, open the project in GitHub Codespaces; the `.devcontainer` folder sets it up.

## Milestones

| M | Chapters | You write | The site gains |
|---|---|---|---|
| M0 | 1-6 | `Pricing`: line totals, Pro volume discount, sales tax | Price check page |
| M1 | 7-9 | `CatalogLoader`: read the item file, reject bad lines, search | Search and data report pages |
| M2 | 10 | `Product` and `ProductCatalog` | Product pages, performance page |
| M3-M5 | 11-12, then deployment | Added as the semester goes | Cart, orders, checkout, and a live site |

Each one adds a short section to `NOTES.md` (see below).

## Your notes for each milestone

For each milestone, add a section to `NOTES.md` with:

1. What you built, in two or three sentences.
2. One design decision you made and why.
3. How you checked that it works, beyond the provided tests.
4. What you used AI for, if anything, and how you checked it.

## Submit and deploy

Commit in small steps and push to GitHub. When you start a milestone, add it to `MILESTONES`, one per line. After that, each push that changes this folder runs the tests for the milestones listed there. Until a milestone is listed, GitHub only builds the store.

From M5 on, a passing push also deploys the store to your server. Until the deploy settings exist, the workflow tests the store and skips the deployment. The M5 instructions cover the server setup and these repository settings:

- Secret `DEPLOY_KEY`: the private SSH key GitHub Actions uses (never commit it)
- Variable `DEPLOY_HOST`: your server's address
- Variable `DEPLOY_USER`: the deploy user on the server

Your repository is private, but still keep passwords, keys, and personal information out of it.
