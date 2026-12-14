# Contribution Guidelines
Before *contributing*, read this guideline.

## Table of Contents
- [What Is a Contribution?](#what-is-a-contribution)
- [Use of Generative AI](#use-of-generative-ai)
- [Requirements](#requirements)
- [Set Up](#set-up)

## What Is a Contribution?
A contribution can be anything that has an effect over the repository. *Commits*, *merges* and *issues* can all be given as an example of a contribution.

- ### Who Can Contribute?
  Because **RC Games** is a high school club, contributions such as *commits* are permitted only to be made by club members. *Closing pull requests* and *issues* are only permitted for [@cagan-elden](https://github.com/cagan-elden) and [@byFabz](https://github.com/byFabz).

  If you are not a member of **RC Games** but still want to contribute you can write *issues*.

- ### What Is an Issue?
  An issue can be anything from *a bug* to *a feature* you want to see in **ProjectShamac**. Before writing *an issue* **check** if there is an **open issue** of the same topic. Duplicates will be closed automatically.

## Use of Generative AI
Although **ProjectShamac** allows *AI assistance* such as *syntax lookups* and *debug help*, any contributions that can be considered **vibe-coded** or made by **coding agents** such as `Claude Code` or `Codex` will be **closed** and **locked**.

## Requirements
Before setting up the repository, make sure to have the following versions on your device:

- Unity **6000.5.1f1**
- .NET **10.0.402**

## Set Up
Setting up the repository is pretty simple, just run:

```
git clone "https://github.com/RawChickenGames/projectShamac"
```

Before working on *a feature* or *a bug*, **never directly work** on **main**.

Switch to a branch associated with that *feature*/*bug*:
```
git switch <branch-name>
```

Or create one and switch if it doesn't exist:
```
git switch -c <branch-name>
```
