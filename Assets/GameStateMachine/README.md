# Game State Machine

Async state machine for Unity built on [UniTask](https://github.com/Cysharp/UniTask) and [VContainer](https://github.com/hadashiA/VContainer).

## Features

- Async state transitions via UniTask
- States with and without payload
- Automatic dependency injection through VContainer
- Concurrent transition guard — queued transitions wait until the current one completes
- `BeforeEnter` / `BeforeExit` hooks for async setup/teardown

## Requirements

- Unity 2022.3+
- [UniTask](https://github.com/Cysharp/UniTask)
- [VContainer](https://github.com/hadashiA/VContainer) 1.19.0+

## Installation

### Via Unity Package Manager (Git URL)

Add the following to your project's `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.gamestatemachine": "https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/GameStateMachine#game-state-machine/v0.1.2",
    "com.cysharp.unitask": "https://github.com/Cysharp/UniTask.git?path=src/UniTask/Assets/Plugins/UniTask",
    "jp.hadashikick.vcontainer": "https://github.com/hadashiA/VContainer.git?path=VContainer/Assets/VContainer#1.19.0"
  }
}
```

Or in Unity: **Window > Package Manager > + > Add package from git URL** and enter:

```
https://github.com/ievgenkuznetsovdev-cpu/GameToolkit.git?path=Assets/GameStateMachine#game-state-machine/v0.1.2
```

### Via local path (for development)

```json
{
  "dependencies": {
    "com.ievgen_kuznetsov_dev.gamestatemachine": "file:../GameToolkit/Assets/GameStateMachine"
  }
}
```

## Usage

### 1. Define a state

Extend `BaseState` for simple states:

```csharp
using Core.GameStateMachine.Scripts;

public class MenuState : BaseState
{
    protected override void Enter()
    {
        // Show menu UI
    }

    protected override void Exit()
    {
        // Hide menu UI
    }
}
```

### 2. Define a state with payload

Implement `IPayload` on your data class and extend `BasePayloadState<T>`:

```csharp
using Core.GameStateMachine;
using Core.GameStateMachine.Scripts;

public class LevelPayload : IPayload
{
    public int LevelIndex { get; set; }
}

public class GameplayState : BasePayloadState<LevelPayload>
{
    protected override void Enter()
    {
        // Payload is available via the Payload property
        int level = Payload.LevelIndex;
    }

    protected override void Exit()
    {
        // Cleanup
    }
}
```

### 3. Register states with VContainer

```csharp
using VContainer;
using VContainer.Unity;
using Core.GameStateMachine;
using Core.GameStateMachine.Scripts;

public class GameLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        builder.Register<IStateMachine, StateMachine>(Lifetime.Singleton);
        builder.Register<MenuState>(Lifetime.Transient);
        builder.Register<GameplayState>(Lifetime.Transient);
    }
}
```

### 4. Transition between states

```csharp
using Core.GameStateMachine;
using VContainer;

public class Bootstrap : IStartable
{
    private readonly IStateMachine _stateMachine;

    [Inject]
    public Bootstrap(IStateMachine stateMachine)
    {
        _stateMachine = stateMachine;
    }

    public async void Start()
    {
        // Enter a simple state
        await _stateMachine.Enter<MenuState>();

        // Enter a state with payload
        await _stateMachine.EnterWithPayload<GameplayState, LevelPayload>(
            new LevelPayload { LevelIndex = 1 });
    }
}
```

### Async hooks

Override `BeforeEnter()` or `BeforeExit()` for async setup/teardown:

```csharp
using Cysharp.Threading.Tasks;
using Core.GameStateMachine.Scripts;

public class LoadingState : BaseState
{
    protected override async UniTask BeforeEnter()
    {
        await LoadAssetsAsync();
    }

    protected override void Enter() { }
    protected override void Exit() { }
}
```

## API Reference

| Type | Description |
|------|-------------|
| `IState` | State with async `EnterState()` and `ExitState()` |
| `IExitableState` | Base interface with `ExitState()` only |
| `IPayloadState<TPayload>` | State that receives a payload on enter |
| `IPayload` | Marker interface for payload data classes |
| `IStateMachine` | `Enter<TState>()` and `EnterWithPayload<TState, TPayload>()` |
| `BaseState` | Abstract class with `Enter()`, `Exit()`, `BeforeEnter()`, `BeforeExit()` hooks |
| `BasePayloadState<T>` | Same as `BaseState` but receives `TPayload` via `Payload` property |
| `StateMachine` | Concrete implementation with VContainer DI and transition guarding |

## Samples

Import via **Package Manager > Game State Machine > Samples**:

- **State Change** — demonstrates switching between states with and without payload

## License

See [LICENSE](LICENSE) for details.