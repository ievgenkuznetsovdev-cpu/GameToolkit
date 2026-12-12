# Changelog

## [0.1.0-alpha] - 2026-12-12
### Added
- `IState`, `IExitableState`, `IPayloadState<TPayload>`, `IStateMachine` interfaces
- `BaseState` and `BasePayloadState<TPayload>` abstract classes with `BeforeEnter`/`BeforeExit` hooks
- `StateMachine` implementation with VContainer DI and UniTask async transitions
- Concurrent transition guard (`IsTransitionInProcess`)
- Sample: State Change — demonstrates switching states with and without payload

