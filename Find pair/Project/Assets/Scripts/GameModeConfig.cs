public enum GameMode { NoTimer, Classic, Hardcore }

public static class GameModeConfig
{
    public static GameMode Selected = GameMode.NoTimer;

    public static (int pairs, bool countdown, int timeLimitSec) Get()
    {
        switch (Selected)
        {
            case GameMode.Classic:   return (pairs: 10, countdown: true,  timeLimitSec: 45);
            case GameMode.Hardcore:  return (pairs: 10, countdown: true,  timeLimitSec: 30);
            case GameMode.NoTimer:
            default:                 return (pairs: 10, countdown: false, timeLimitSec: 0);
        }
    }
}