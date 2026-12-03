public static class DataManager
{
    // Enum to represent the different difficulty levels of the game
    public enum Difficulty : byte { Easy, Normal, Hard }
    // Enum to represent the different game modes of the game
    public enum GameMode : byte { Normal, Endless }
    public static Difficulty difficulty; // Difficulty of the game
    public static GameMode gameMode; // Game mode of the game
    public static int score; // Player's achieved score
    public static int timeSurvived; // Player's time survived
    public static int trashLevel; // Trash level when the game ended
}
