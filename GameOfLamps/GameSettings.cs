namespace GameOfLamps
{
	/// <summary>
	/// Хранит основные пользовательские настройки игрового процесса.
	/// </summary>
	public class GameSettings
	{
		public int LampCount { get; set; }

		public int ActivationIntervalMs { get; set; }

		public int GlowDurationMs { get; set; }

		public Color ActiveLampColor { get; set; }

		public GameSettings()
		{
			LampCount = 20;
			ActivationIntervalMs = 1000;
			GlowDurationMs = 1000;
			ActiveLampColor = Color.Gold;
		}
	}
}