namespace GameOfLamps
{
	/// <summary>
	/// Описывает лампочку как игровой элемент.
	/// </summary>
	public class LampInfo
	{
		public Button LampButton { get; }

		public bool IsActive { get; set; }

		public int Index { get; }

		public LampInfo(Button lampButton, int index)
		{
			LampButton = lampButton;
			Index = index;
			IsActive = false;
		}
	}
}