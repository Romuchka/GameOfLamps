using System.Drawing.Drawing2D;
using System.Linq;

namespace GameOfLamps
{
	public partial class Form1 : Form
	{
		private readonly List<LampInfo> lamps = new List<LampInfo>();
		private readonly Random random = new Random();

		private readonly GameSettings gameSettings = new GameSettings();
		private readonly GameStatistics gameStatistics = new GameStatistics();

		private readonly Color inactiveLampColor = Color.LightGray;

		private LampInfo? activeLamp = null;

		private readonly System.Windows.Forms.Timer activationTimer = new System.Windows.Forms.Timer();
		private readonly System.Windows.Forms.Timer glowTimer = new System.Windows.Forms.Timer();

		private bool isGameRunning = false;
		private bool isPaused = false;

		public Form1()
		{
			InitializeComponent();

			activationTimer.Tick += ActivationTimer_Tick;
			glowTimer.Tick += GlowTimer_Tick;

			pnlColor.BackColor = gameSettings.ActiveLampColor;

			btnApplySettings.Click += btnApplySettings_Click;
			btnChooseColor.Click += btnChooseColor_Click;
			btnStartNewGame.Click += btnStartNewGame_Click;
			btnPause.Click += btnPause_Click;
			btnResetStats.Click += btnResetStats_Click;

			btnStartNewGame.Size = new Size(150, 50);

			LoadSettingsFromControls();
			CreateLamps(gameSettings.LampCount);
			UpdateStatisticsLabels();
			btnPause.Enabled = false;
		}

		/// <summary>
		/// Считывает параметры игры из элементов пользовательского интерфейса.
		/// </summary>
		private void LoadSettingsFromControls()
		{
			gameSettings.LampCount = (int)nudLampCount.Value;
			gameSettings.ActiveLampColor = pnlColor.BackColor;
			gameSettings.ActivationIntervalMs = (int)nudActivationInterval.Value * 1000;
			gameSettings.GlowDurationMs = (int)nudGlowDuration.Value * 1000;
		}

		private void btnApplySettings_Click(object? sender, EventArgs e)
		{
			LoadSettingsFromControls();

			if (!ValidateSettings())
				return;

			StopTimers();
			ResetLamps();

			isGameRunning = false;
			isPaused = false;
			btnPause.Text = "Пауза";
			btnPause.Enabled = false;

			CreateLamps(gameSettings.LampCount);
		}
		private void btnChooseColor_Click(object? sender, EventArgs e)
		{
			using (ColorDialog cd = new ColorDialog())
			{
				cd.Color = gameSettings.ActiveLampColor;
				cd.FullOpen = true;

				if (cd.ShowDialog() == DialogResult.OK)
				{
					gameSettings.ActiveLampColor = cd.Color;
					pnlColor.BackColor = cd.Color;

					if (activeLamp?.IsActive == true)
						activeLamp.LampButton.BackColor = cd.Color;
				}
			}
		}

		private void btnStartNewGame_Click(object? sender, EventArgs e) => StartNewGame();
		private void btnPause_Click(object? sender, EventArgs e) => TogglePause();
		private void btnResetStats_Click(object? sender, EventArgs e)
		{
			gameStatistics.Reset();
			UpdateStatisticsLabels();
		}

		/// <summary>
		/// Запускает новую игру с текущими параметрами.
		/// </summary>
		private void StartNewGame()
		{
			LoadSettingsFromControls();

			if (!ValidateSettings())
				return;

			if (lamps.Count != gameSettings.LampCount)
				CreateLamps(gameSettings.LampCount);

			gameStatistics.Reset();
			UpdateStatisticsLabels();

			ResetLamps();
			StopTimers();

			isGameRunning = true;
			isPaused = false;
			btnPause.Text = "Пауза";
			btnPause.Enabled = true;

			StartTimers();
			ActivateRandomLamp();
		}

		/// <summary>
		/// Запускает таймер активации лампочек.
		/// </summary>
		private void StartTimers()
		{
			activationTimer.Interval = gameSettings.ActivationIntervalMs;
			activationTimer.Start();
		}

		/// <summary>
		/// Останавливает все используемые в игре таймеры.
		/// </summary>
		private void StopTimers()
		{
			activationTimer.Stop();
			glowTimer.Stop();
		}
		/// <summary>
		/// Переключает состояние паузы игрового процесса.
		/// </summary>
		private void TogglePause()
		{
			if (!isGameRunning) return;

			isPaused = !isPaused;
			btnPause.Text = isPaused ? "Продолжить" : "Пауза";

			if (isPaused)
			{
				StopTimers();

				if (activeLamp != null)
				{
					activeLamp.IsActive = false;
					activeLamp.LampButton.BackColor = inactiveLampColor;
					activeLamp = null;
				}
			}
			else
			{
				StartTimers();
			}
		}

		/// <summary>
		/// Обрабатывает появление новой лампочки по таймеру активации.
		/// </summary>
		private void ActivationTimer_Tick(object? sender, EventArgs e)
		{
			if (isPaused || !isGameRunning) return;

			if (activeLamp?.IsActive == true)
				HandleMiss();

			ActivateRandomLamp();
		}

		/// <summary>
		/// Обрабатывает истечение времени свечения активной лампочки.
		/// </summary>
		private void GlowTimer_Tick(object? sender, EventArgs e)
		{
			if (activeLamp?.IsActive == true)
			{
				HandleMiss();
			}
		}

		/// <summary>
		/// Активирует случайную лампочку, исключая повторное появление
		/// того же элемента подряд при наличии нескольких лампочек.
		/// </summary>
		private void ActivateRandomLamp()
		{
			if (lamps.Count == 0)
				return;

			LampInfo? previousLamp = activeLamp;

			if (activeLamp != null)
			{
				activeLamp.IsActive = false;
				activeLamp.LampButton.BackColor = inactiveLampColor;
			}

			LampInfo nextLamp;

			if (lamps.Count == 1)
			{
				nextLamp = lamps[0];
			}
			else
			{
				do
				{
					nextLamp = lamps[random.Next(lamps.Count)];
				}
				while (nextLamp == previousLamp);
			}

			activeLamp = nextLamp;
			activeLamp.IsActive = true;
			activeLamp.LampButton.BackColor = gameSettings.ActiveLampColor;

			gameStatistics.IncrementFlashes();
			UpdateStatisticsLabels();

			glowTimer.Stop();
			glowTimer.Interval = gameSettings.GlowDurationMs;
			glowTimer.Start();
		}

		/// <summary>
		/// Фиксирует пропуск активной лампочки и обновляет статистику.
		/// </summary>
		private void HandleMiss()
		{
			if (activeLamp?.IsActive == true)
			{
				gameStatistics.IncrementMissedFlashes();
				UpdateStatisticsLabels();

				activeLamp.IsActive = false;
				activeLamp.LampButton.BackColor = inactiveLampColor;
				activeLamp = null;
			}
			glowTimer.Stop();
		}

		/// <summary>
		/// Обрабатывает щелчок пользователя по лампочке.
		/// </summary>
		private void Lamp_Click(object? sender, EventArgs e)
		{
			if (!isGameRunning || isPaused) return;
			if (sender is not Button clickedButton) return;

			var lamp = lamps.FirstOrDefault(l => l.LampButton == clickedButton);
			if (lamp?.IsActive == true)
			{
				lamp.IsActive = false;
				lamp.LampButton.BackColor = inactiveLampColor;

				if (activeLamp == lamp)
					activeLamp = null;

				glowTimer.Stop();

				gameStatistics.IncrementSuccessfulHits();
				UpdateStatisticsLabels();

			}
		}
		/// <summary>
		/// Сбрасывает состояние всех лампочек на игровом поле.
		/// </summary>
		private void ResetLamps()
		{
			foreach (var lamp in lamps)
			{
				lamp.IsActive = false;
				lamp.LampButton.BackColor = inactiveLampColor;

			}

			activeLamp = null;
			glowTimer.Stop();
		}

		/// <summary>
		/// Создает игровое поле с указанным количеством лампочек.
		/// </summary>
		private void CreateLamps(int count)
		{
			tableLamps.SuspendLayout();

			tableLamps.Controls.Clear();
			tableLamps.RowStyles.Clear();
			tableLamps.ColumnStyles.Clear();
			lamps.Clear();
			activeLamp = null;

			if (count < 1) count = 1;

			int columns = (int)Math.Ceiling(Math.Sqrt(count));
			int rows = (int)Math.Ceiling(count / (double)columns);

			tableLamps.ColumnCount = columns;
			tableLamps.RowCount = rows;

			for (int c = 0; c < columns; c++)
				tableLamps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));

			for (int r = 0; r < rows; r++)
				tableLamps.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

			for (int i = 0; i < count; i++)
			{
				Button lampButton = new Button
				{
					Text = string.Empty,
					Size = new Size(60, 60),
					Dock = DockStyle.None,
					Anchor = AnchorStyles.None,
					Margin = new Padding(8),
					FlatStyle = FlatStyle.Flat,
					FlatAppearance = { BorderSize = 0 },
					BackColor = inactiveLampColor
				};

				lampButton.Resize += Lamp_Resize;
				lampButton.Click += Lamp_Click;

				LampInfo lampInfo = new LampInfo(lampButton, i);
				lamps.Add(lampInfo);

				int row = i / columns;
				int col = i % columns;
				tableLamps.Controls.Add(lampButton, col, row);

				MakeCircular(lampButton);
			}

			tableLamps.ResumeLayout(true);
		}

		/// <summary>
		/// Поддерживает круглую форму лампочки при изменении ее размера.
		/// </summary>
		private void Lamp_Resize(object? sender, EventArgs e)
		{
			if (sender is Control lamp)
				MakeCircular(lamp);
		}

		/// <summary>
		/// Преобразует кнопку в элемент круглой формы.
		/// </summary>
		private void MakeCircular(Control control)
		{
			int diameter = Math.Min(control.Width, control.Height);
			if (diameter <= 0) return;

			using GraphicsPath path = new GraphicsPath();
			path.AddEllipse(0, 0, diameter - 1, diameter - 1);

			control.Region?.Dispose();
			control.Region = new Region(path);
		}

		/// <summary>
		/// Обновляет подписи статистики на форме.
		/// </summary>
		private void UpdateStatisticsLabels()
		{
			lblTotalFlashes.Text = gameStatistics.TotalFlashes.ToString();
			lblMissedFlashes.Text = gameStatistics.MissedFlashes.ToString();
			lblSuccessfulHits.Text = gameStatistics.SuccessfulHits.ToString();
		}


		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			StopTimers();
			base.OnFormClosing(e);
		}
		/// <summary>
		/// Проверяет корректность временных параметров игры.
		/// </summary>
		/// <returns>
		/// Возвращает true, если параметры допустимы, иначе false.
		/// </returns>
		private bool ValidateSettings()
		{
			if (gameSettings.GlowDurationMs > gameSettings.ActivationIntervalMs)
			{
				MessageBox.Show(
					"Длительность свечения не может быть больше интервала активации.",
					"Некорректные параметры",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);

				return false;
			}

			return true;
		}

	}
}