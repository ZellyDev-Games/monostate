using UnityEngine;

namespace ZellyDevGames.Monostate
{
    /// <summary>
    /// Machine is a simple, extensible state machine implementation that can be used right
    /// out of the box, or be extended to capture specialized state for your game.
    /// </summary>
    public class Machine : MonoBehaviour
    {
        /// <summary>
        /// CurrentState holds the current GameState that Update and FixedUpdate are called against.
        /// </summary>
        public GameState CurrentState { get; private set; }

        /// <summary>
        /// ChangeState will call OnExit of the CurrentState if it isn't null, set the current
        /// state to the provided GameState, then call OnEnter which gives it a reference to the owning Machine
        /// </summary>
        /// <param name="newState"></param>
        public void ChangeState(GameState newState)
        {
            CurrentState?.OnExit();
            CurrentState = newState;
            CurrentState.OnEnter(this);
        }
        
        /// <summary>
        /// Unity lifecycle hook called on every frame.  Calls the CurrentState's Update function with
        /// the delta time since last frame. 
        /// </summary>
        protected virtual void Update()
        {
            CurrentState?.Update(Time.deltaTime);
        }

        /// <summary>
        /// Unity lifecycle hook called on every physics update.  Calls the CurrentState's FixedUpdate function
        /// with the delta time since the last FixedUpdate.
        /// </summary>
        protected virtual void FixedUpdate()
        {
            CurrentState?.FixedUpdate(Time.fixedDeltaTime);
        }
    }
}
