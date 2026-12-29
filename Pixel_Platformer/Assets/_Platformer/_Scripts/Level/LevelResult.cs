namespace PixelPlatformer
{
    /// <summary>
    /// Result of the level used to show on Win Screen
    /// </summary>
    [System.Serializable]
    public struct LevelResult
    {
        public int starsEarned;
        public int fruitsCollected;
        public int enemiesDefeated;
        public int totalFruits;
        public int totalEnemies;
        public float timeTaken;
        public float score;
        public float bestScore;
        public bool isNewBest;
    }
}