# Monostate
A simple, extensible state machine framework and implementation for Unity.

## Usage
1. Create classes deriving from `ZellyDevGames.monostate.GameState` to represent states in your game.
1. On each `GameState` Optionally implement:
   1. `OnEnter(ZellyDevGames.monostate.Machine)` (Called when Machine activates this state).
   1. `OnExit()` (Called right before Machine changes this state with a new one).
   1. `Update(float deltaTime)` (Called on Unity's `Update` hook via the Machine).
   1. `FixedUpdate(float fixedDeltaTime)` (Called on Unit's `FixedUpdate` hook via the Machine).
1. Create a GameObject in your scene and attach a `Machine (ZellyDevGames.monostate)` to it.
1. Call `ChangeState(ZellyDevGames.monostate.GameState newState)` against the Machine instance.

## Protips:
* States enforce their own graph;  i.e. individual states are responsible for transitioning to new states 
via `Machine.ChangeState` The Machine itself does no validation of state transitions (though it would not be difficult
to create a new class inheriting from Machine that does.  This sort of extensibility is encouraged).
* You can get away without calling base.OnExit or base.Update/FixedUpdate in overriding methods.  But NOT on `OnEnter`.
`OnEnter`'s base call sets the reference to the owning state machine which you need to `ChangeState` or access data 
you're storing in the Machine. (You can, of course, do this yourself in the 
overridding method, but why would you?).
* Extensibility is highly encouraged.  The base Machine has no data stores, if you want to store references to objects
in your game just create a new class that inherits from `ZellyDevGames.monostate.Machine`.
  * If you do this, it's also a good idea to create a corresponding specialized `GameState` class maybe with a protected
  property that references the casted specialized type so you don't have to cast in your code all day long.