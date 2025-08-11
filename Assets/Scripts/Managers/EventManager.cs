using Models.Enums;

namespace Manager
{
    public static class EventManager
    {
        public delegate void UserLookAt(EDirection direction);
        public delegate void GameState(EGameState state);
        public delegate void RoundState(ERoundState state, int score);
        
        
        
        public static event UserLookAt OnUserLookAt;
        public static event GameState OnGameStateChange;
        public static event RoundState OnRoundStateChange;
        
        
        
        public static void DelegateUserLookAt(EDirection direction)
        {
            OnUserLookAt?.Invoke(direction);
        }
        public static void DelegateGameStateChanged(EGameState state)
        {
            OnGameStateChange?.Invoke(state);
        }
        public static void DelegateRoundStateChange(ERoundState state, int score)
        {
            OnRoundStateChange?.Invoke(state, score);
        }
        public static void DelegateRoundStateChange(ERoundState state)
        {
            OnRoundStateChange?.Invoke(state, 0);
        }
    }
}