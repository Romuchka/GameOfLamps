namespace GameOfLamps
{
	/// <summary>
	/// Хранит статистику игрового процесса.
	/// </summary>
	public class GameStatistics
    {
        public int TotalFlashes { get; private set; }
        public int MissedFlashes { get; private set; }
        public int SuccessfulHits { get; private set; }

        public void IncrementFlashes()
        {
            TotalFlashes++;
        }

        public void IncrementMissedFlashes()
        {
            MissedFlashes++;
        }

        public void IncrementSuccessfulHits()
        {
            SuccessfulHits++;
        }

        public void Reset()
        {
            TotalFlashes = 0;
            MissedFlashes = 0;
            SuccessfulHits = 0;
        }
    }
}