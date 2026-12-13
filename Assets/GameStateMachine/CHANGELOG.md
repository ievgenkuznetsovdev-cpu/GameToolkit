# Changelog

## [0.1.2] - 2026-12-13
### Added
- `ILocalStateMachine` interface extending `IStateMachine` with `AddState`/`RemoveState` methods
- `StateMachineLocal` implementation with manual state registration via Dictionary (no VContainer dependency)
- Sample: Local State Machine — demonstrates multiple independent `StateMachineLocal` instances in a HorizontalLayoutGroup with dynamic creation/removal

## [0.1.1] - 2026-12-12
### Added
- `IState`, `IExitableState`, `IPayloadState<TPayload>`, `IStateMachine` interfaces
- `BaseState` and `BasePayloadState<TPayload>` abstract classes with `BeforeEnter`/`BeforeExit` hooks
- `StateMachine` implementation with VContainer DI and UniTask async transitions
- Concurrent transition guard (`IsTransitionInProcess`)
- Sample: State Change — demonstrates switching states with and without payload

