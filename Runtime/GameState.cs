namespace ZellyDevGames.Monostate
{
    public class GameState
    {
        protected Machine Machine;
        
        public virtual void OnEnter(Machine machine)
        {
            Machine = machine;
        }

        public virtual void OnExit() { }
        public virtual void Update(float deltaTime) { }
        public virtual void FixedUpdate(float fixedDeltaTime) { }
    }
}
