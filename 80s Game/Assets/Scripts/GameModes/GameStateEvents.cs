namespace GameplayEvents
{
    public enum GameStateEventType
    {
        Setup,
        RoundEnd,
        GameEnd,
        Quit
    }

    public class GameStateEvent : IGameplayMessage
    {
        public GameStateEventType EventType;
        public EGameMode GameMode;
        public GameStateEvent(GameStateEventType eventType) { 
            EventType = eventType;
        }
    }
}