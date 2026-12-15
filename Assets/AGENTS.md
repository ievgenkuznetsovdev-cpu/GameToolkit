# GameToolkit

Unity package library for gamedev: StateMachine, Pool, EventBus, AudioSystem, etc.

## Repository Structure

Each module lives in its own folder under `Assets/` (e.g., `Assets/GameStateMachine/`).

## Module Structure (Unity Custom Package Layout)

Every module follows the [Unity custom package structure](https://docs.unity3d.com/6000.1/Documentation/Manual/cus-samples.html):

```
Assets/<ModuleName>/
├── package.json              # Package metadata, dependencies, samples list
├── CHANGELOG.md              # Version history
├── Documentation~/           # Docs (tilde-ignored by Unity)
├── Editor/                   # Editor-only scripts and assembly definition
├── Runtime/                  # Runtime code
│   ├── <ModuleName>.Runtime.asmdef
│   ├── Interfaces/           # Contracts / abstractions
│   └── Scripts/              # Implementations
├── Samples~/                 # Sample content (tilde-ignored by Unity)
│   └── <SampleName>/        # Each sample in its own subfolder
└── Tests/                    # Unit/integration tests
    ├── Editor/
    └── Runtime/
```

## Conventions

- **Package naming**: `com.ievgen_kuznetsov_dev.<modulename>` (lowercase, no separators in module name).
- **Assembly definitions**: each module has its own `.asmdef` per context (Runtime, Editor, Tests).
- **Versioning**: SemVer with pre-release tags (e.g., `0.1.0-alpha`).
- **Dependencies**: declared in `package.json` via git URLs with version tags.
- **Samples~ folder**: use tilde suffix so Unity ignores it; list samples in `package.json` `samples` array.

## When Creating a New Module

1. Create `Assets/<ModuleName>/` with the folder structure above.
2. Add `package.json` following the existing `GameStateMachine/package.json` as a template.
3. Create assembly definitions for Runtime, Editor, and Tests.
4. Add `CHANGELOG.md` with initial entry.
5. Keep interfaces in `Runtime/Interfaces/`, implementations in `Runtime/Scripts/`.

## AI Tooling

- [Commands](../.claude/commands/README.md) — slash commands for common tasks
- [Skills](../.claude/skills/README.md) — reusable skill definitions
- [Agents](../.claude/agents/README.md) — custom agent definitions
