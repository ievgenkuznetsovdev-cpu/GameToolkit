---
name: update-module-info
description: "Update or create module metadata files (package.json, README.md, CHANGELOG.md, LICENSE) for a GameToolkit module."
metadata:
  author: ievgen.kuznetsov@gmail.com
  version: 0.1.0
---

# update-module-info

Update or create module metadata files (package.json, README.md, CHANGELOG.md, LICENSE) for a GameToolkit module.

## Usage

```
/update-module-info <ModuleName> [version]
```

- `<ModuleName>` — folder name under `Assets/` (e.g. `AudioManager`, `GameStateMachine`)
- `[version]` — (optional) new SemVer version to add to CHANGELOG. If omitted, only missing files are created/updated.

## Instructions

You are updating module metadata for a Unity custom package inside this GameToolkit repository.
The module lives at `Assets/<ModuleName>/`.

Use `Assets/GameStateMachine/` as the **reference module** — it has the canonical structure for package.json, README.md, CHANGELOG.md, and LICENSE.

### Step 0 — Gather context

1. Read all existing files in `Assets/<ModuleName>/` to understand what the module does.
2. Read all `.cs` files under `Assets/<ModuleName>/Runtime/` (Interfaces/ and Scripts/) to understand:
   - Public API (interfaces, classes, methods)
   - Dependencies (using directives, especially third-party like UniTask, VContainer, Addressables, etc.)
   - The module's purpose and features
3. Read `Assets/<ModuleName>/Editor/` if it exists for editor tooling context.
4. Check for existing `Samples~/` folders.
5. Read the reference files for format:
   - `Assets/GameStateMachine/package.json`
   - `Assets/GameStateMachine/README.md`
   - `Assets/GameStateMachine/CHANGELOG.md`
   - `Assets/GameStateMachine/LICENSE`

### Step 1 — Collect missing information from the developer

Before creating or updating any files, identify what information you **cannot** derive from the code and ASK the developer. Collect all missing info in a **single question** — do not ask one thing at a time.

Information you CAN derive from code (do NOT ask about these):
- Module name and display name (from folder name and asmdef)
- Dependencies (from `using` directives and asmdef references)
- Public API (from interfaces and classes)
- Features (from code analysis)
- Samples (from `Samples~/` subfolders)

Information you MUST ask about if missing or unclear:
- **description** — one-line summary for package.json (if you can't confidently infer it)
- **version** — current version if no package.json exists yet (suggest `0.1.0-alpha`)
- **minimum Unity version** — default to `6000.0` if not specified
- **keywords** — for package.json (suggest some based on code, let developer confirm)
- **what changed** — if a version number was provided but you can't determine what's new from recent git history
- **any additional dependencies** not visible in `using` directives (e.g., packages that need manual installation)

Format the question clearly:

```
I need some information to complete the module metadata for <ModuleName>:

1. **Description**: <your best guess or "What is the one-line description?">
2. **Version**: <current version or suggestion>
3. ...

Please confirm or correct each item.
```

### Step 2 — package.json (MOST IMPORTANT)

Create or update `Assets/<ModuleName>/package.json` following this exact structure:

```json
{
  "name": "com.ievgen_kuznetsov_dev.<modulename_lowercase_no_separators>",
  "version": "<version>",
  "displayName": "<Display Name>",
  "description": "<one-line description>",
  "unity": "<minimum_unity_version>",
  "dependencies": {
    // Only include actual package dependencies with git URLs or version ranges
    // Derive from asmdef references and using directives
  },
  "keywords": [
    // Relevant keywords
  ],
  "author": {
    "name": "Ievgen Kuznetsov",
    "email": "ievgen.kuznetsov.dev@gmail.com",
    "url": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit"
  },
  "samples": [
    // Only if Samples~/ subfolders exist
    // { "displayName": "...", "description": "...", "path": "Samples~/FolderName" }
  ]
}
```

Rules:
- Package name: `com.ievgen_kuznetsov_dev.<modulename>` (all lowercase, no hyphens/underscores in module part)
- Dependencies: use git URLs with version tags (match the format in GameStateMachine/package.json)
- Known dependency URLs:
  - UniTask: `"com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask"`
  - VContainer: `"jp.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0"`
  - Addressables: `"com.unity.addressables": "1.21.21"` (Unity registry, use version range)
- If the module depends on another GameToolkit module, use git URL: `"com.ievgen_kuznetsov_dev.<other>": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/<OtherModule>#v<version>"`
- Only include `"samples"` array if `Samples~/` subfolders actually exist

### Step 3 — README.md

Create or update `Assets/<ModuleName>/README.md` following this structure (derived from GameStateMachine/README.md):

```markdown
# <Display Name>

<One-line description.>

## Features

- <feature 1 derived from code>
- <feature 2>
- ...

## Requirements

- Unity <version>+
- <dependency 1 with link>
- <dependency 2 with link>

## Installation

### Via Unity Package Manager (Git URL)

Add the following to your project's `Packages/manifest.json`:

\```json
{
  "dependencies": {
    "<package_name>": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/<ModuleName>#v<version>",
    // ... other dependencies
  }
}
\```

Or in Unity: **Window > Package Manager > + > Add package from git URL** and enter:

\```
https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/<ModuleName>#v<version>
\```

### Via local path (for development)

\```json
{
  "dependencies": {
    "<package_name>": "file:../GameToolkit/Assets/<ModuleName>"
  }
}
\```

## Usage

### <usage examples derived from code — show the main public API>

## API Reference

| Type | Description |
|------|-------------|
| `<Interface/Class>` | <description> |
| ... | ... |

## Samples

<Only if samples exist — list them>

## License

See [LICENSE](LICENSE) for details.
```

Rules:
- Derive features, API reference, and usage examples from actual code — read the interfaces and implementations
- Include ALL public types in the API reference table
- Usage examples should be realistic and show the primary workflow
- If existing README.md has content, preserve any manually-written sections that add value beyond what you generate

### Step 4 — CHANGELOG.md

**If the file does not exist**: create it with an initial entry:

```markdown
# Changelog

## [<version>] - <YYYY-MM-DD>
### Added
- <list what exists in the module currently>
```

**If the file exists and a new version is provided**: prepend a new version entry at the top (after the `# Changelog` heading). Do NOT modify existing entries. Derive the changes from:
1. Git history: `git log --oneline` for recent commits affecting this module
2. The developer's description of what changed (asked in Step 1 if needed)

Format for new entries:
```markdown
## [<new_version>] - <YYYY-MM-DD>
### Added
- <new features>
### Changed
- <modifications to existing features>
### Fixed
- <bug fixes>
### Removed
- <removed features>
```

Only include sections (Added/Changed/Fixed/Removed) that apply.

### Step 5 — LICENSE

If `Assets/<ModuleName>/LICENSE` does not exist, create it with the MIT License:

```
MIT License

Copyright (c) <current_year> Ievgen Kuznetsov

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

If LICENSE already exists, do NOT modify it.

### Step 6 — Summary

After all files are created/updated, provide a brief summary:

```
Module info updated for <ModuleName>:
- [created/updated] package.json (v<version>)
- [created/updated/skipped] README.md
- [created/updated/skipped] CHANGELOG.md
- [created/skipped] LICENSE
```
