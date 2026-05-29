namespace GameOfLamps
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

		#region Windows Form Designer generated code

		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			btnPause = new Button();
			pnlColor = new Panel();
			btnChooseColor = new Button();
			btnApplySettings = new Button();
			nudGlowDuration = new NumericUpDown();
			nudActivationInterval = new NumericUpDown();
			nudLampCount = new NumericUpDown();
			label3 = new Label();
			label2 = new Label();
			label1 = new Label();
			label4 = new Label();
			label5 = new Label();
			label6 = new Label();
			lblSuccessfulHits = new Label();
			lblTotalFlashes = new Label();
			lblMissedFlashes = new Label();
			btnResetStats = new Button();
			tableLamps = new TableLayoutPanel();
			groupBox1 = new GroupBox();
			groupBox2 = new GroupBox();
			btnStartNewGame = new Button();
			((System.ComponentModel.ISupportInitialize)nudGlowDuration).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudActivationInterval).BeginInit();
			((System.ComponentModel.ISupportInitialize)nudLampCount).BeginInit();
			groupBox1.SuspendLayout();
			groupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// btnPause
			// 
			btnPause.Anchor = AnchorStyles.Right;
			btnPause.Location = new Point(207, 164);
			btnPause.Margin = new Padding(3, 4, 3, 4);
			btnPause.Name = "btnPause";
			btnPause.Size = new Size(155, 39);
			btnPause.TabIndex = 10;
			btnPause.Text = "Пауза";
			btnPause.UseVisualStyleBackColor = true;
			// 
			// pnlColor
			// 
			pnlColor.BackColor = Color.Yellow;
			pnlColor.Location = new Point(476, 25);
			pnlColor.Margin = new Padding(3, 4, 3, 4);
			pnlColor.Name = "pnlColor";
			pnlColor.Size = new Size(51, 50);
			pnlColor.TabIndex = 8;
			// 
			// btnChooseColor
			// 
			btnChooseColor.Location = new Point(371, 25);
			btnChooseColor.Margin = new Padding(3, 4, 3, 4);
			btnChooseColor.Name = "btnChooseColor";
			btnChooseColor.Size = new Size(99, 50);
			btnChooseColor.TabIndex = 7;
			btnChooseColor.Text = "Выбрать цвет";
			btnChooseColor.UseVisualStyleBackColor = true;
			// 
			// btnApplySettings
			// 
			btnApplySettings.Location = new Point(7, 164);
			btnApplySettings.Margin = new Padding(3, 4, 3, 4);
			btnApplySettings.Name = "btnApplySettings";
			btnApplySettings.Size = new Size(155, 39);
			btnApplySettings.TabIndex = 6;
			btnApplySettings.Text = "Применить";
			btnApplySettings.UseVisualStyleBackColor = true;
			// 
			// nudGlowDuration
			// 
			nudGlowDuration.Location = new Point(225, 115);
			nudGlowDuration.Margin = new Padding(3, 4, 3, 4);
			nudGlowDuration.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
			nudGlowDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			nudGlowDuration.Name = "nudGlowDuration";
			nudGlowDuration.Size = new Size(137, 27);
			nudGlowDuration.TabIndex = 5;
			nudGlowDuration.Value = new decimal(new int[] { 1, 0, 0, 0 });
			// 
			// nudActivationInterval
			// 
			nudActivationInterval.Location = new Point(225, 65);
			nudActivationInterval.Margin = new Padding(3, 4, 3, 4);
			nudActivationInterval.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
			nudActivationInterval.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			nudActivationInterval.Name = "nudActivationInterval";
			nudActivationInterval.Size = new Size(137, 27);
			nudActivationInterval.TabIndex = 4;
			nudActivationInterval.Value = new decimal(new int[] { 1, 0, 0, 0 });
			// 
			// nudLampCount
			// 
			nudLampCount.Location = new Point(225, 24);
			nudLampCount.Margin = new Padding(3, 4, 3, 4);
			nudLampCount.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
			nudLampCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
			nudLampCount.Name = "nudLampCount";
			nudLampCount.Size = new Size(137, 27);
			nudLampCount.TabIndex = 3;
			nudLampCount.Value = new decimal(new int[] { 9, 0, 0, 0 });
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(7, 116);
			label3.Name = "label3";
			label3.Size = new Size(213, 20);
			label3.TabIndex = 2;
			label3.Text = "Длительность свечения (сек):";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(7, 72);
			label2.Name = "label2";
			label2.Size = new Size(192, 20);
			label2.TabIndex = 1;
			label2.Text = "Интервал активации (сек):";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(7, 25);
			label1.Name = "label1";
			label1.Size = new Size(165, 20);
			label1.TabIndex = 0;
			label1.Text = "Количество лампочек:";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(7, 32);
			label4.Name = "label4";
			label4.Size = new Size(117, 20);
			label4.TabIndex = 0;
			label4.Text = "Всего вспышек:";
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(7, 63);
			label5.Name = "label5";
			label5.Size = new Size(153, 20);
			label5.TabIndex = 1;
			label5.Text = "Неудачных попыток:";
			// 
			// label6
			// 
			label6.AutoSize = true;
			label6.Location = new Point(7, 92);
			label6.Name = "label6";
			label6.Size = new Size(148, 20);
			label6.TabIndex = 6;
			label6.Text = "Успешных попыток:";
			// 
			// lblSuccessfulHits
			// 
			lblSuccessfulHits.AutoSize = true;
			lblSuccessfulHits.Location = new Point(154, 92);
			lblSuccessfulHits.Name = "lblSuccessfulHits";
			lblSuccessfulHits.Size = new Size(17, 20);
			lblSuccessfulHits.TabIndex = 5;
			lblSuccessfulHits.Text = "0";
			// 
			// lblTotalFlashes
			// 
			lblTotalFlashes.AutoSize = true;
			lblTotalFlashes.Location = new Point(122, 32);
			lblTotalFlashes.Name = "lblTotalFlashes";
			lblTotalFlashes.Size = new Size(17, 20);
			lblTotalFlashes.TabIndex = 2;
			lblTotalFlashes.Text = "0";
			// 
			// lblMissedFlashes
			// 
			lblMissedFlashes.AutoSize = true;
			lblMissedFlashes.Location = new Point(166, 63);
			lblMissedFlashes.Name = "lblMissedFlashes";
			lblMissedFlashes.Size = new Size(17, 20);
			lblMissedFlashes.TabIndex = 3;
			lblMissedFlashes.Text = "0";
			// 
			// btnResetStats
			// 
			btnResetStats.Location = new Point(7, 124);
			btnResetStats.Margin = new Padding(3, 4, 3, 4);
			btnResetStats.Name = "btnResetStats";
			btnResetStats.Size = new Size(162, 36);
			btnResetStats.TabIndex = 4;
			btnResetStats.Text = "Сбросить статистику";
			btnResetStats.UseVisualStyleBackColor = true;
			// 
			// tableLamps
			// 
			tableLamps.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			tableLamps.AutoScroll = true;
			tableLamps.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 817F));
			tableLamps.Location = new Point(201, 344);
			tableLamps.Margin = new Padding(3, 4, 3, 4);
			tableLamps.Name = "tableLamps";
			tableLamps.Size = new Size(817, 293);
			tableLamps.TabIndex = 2;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add(nudLampCount);
			groupBox1.Controls.Add(btnPause);
			groupBox1.Controls.Add(label1);
			groupBox1.Controls.Add(label2);
			groupBox1.Controls.Add(label3);
			groupBox1.Controls.Add(pnlColor);
			groupBox1.Controls.Add(nudActivationInterval);
			groupBox1.Controls.Add(nudGlowDuration);
			groupBox1.Controls.Add(btnChooseColor);
			groupBox1.Controls.Add(btnApplySettings);
			groupBox1.Location = new Point(14, 16);
			groupBox1.Margin = new Padding(3, 4, 3, 4);
			groupBox1.Name = "groupBox1";
			groupBox1.Padding = new Padding(3, 4, 3, 4);
			groupBox1.Size = new Size(543, 273);
			groupBox1.TabIndex = 11;
			groupBox1.TabStop = false;
			groupBox1.Text = "Настройки игры";
			// 
			// groupBox2
			// 
			groupBox2.Controls.Add(btnStartNewGame);
			groupBox2.Controls.Add(label4);
			groupBox2.Controls.Add(label6);
			groupBox2.Controls.Add(lblSuccessfulHits);
			groupBox2.Controls.Add(btnResetStats);
			groupBox2.Controls.Add(label5);
			groupBox2.Controls.Add(lblMissedFlashes);
			groupBox2.Controls.Add(lblTotalFlashes);
			groupBox2.Location = new Point(618, 16);
			groupBox2.Margin = new Padding(3, 4, 3, 4);
			groupBox2.Name = "groupBox2";
			groupBox2.Padding = new Padding(3, 4, 3, 4);
			groupBox2.Size = new Size(522, 273);
			groupBox2.TabIndex = 12;
			groupBox2.TabStop = false;
			groupBox2.Text = "Статистика";
			// 
			// btnStartNewGame
			// 
			btnStartNewGame.Location = new Point(175, 124);
			btnStartNewGame.Margin = new Padding(3, 4, 3, 4);
			btnStartNewGame.MaximumSize = new Size(158, 36);
			btnStartNewGame.MinimumSize = new Size(158, 36);
			btnStartNewGame.Name = "btnStartNewGame";
			btnStartNewGame.Size = new Size(158, 36);
			btnStartNewGame.TabIndex = 7;
			btnStartNewGame.Text = "Начать новую игру";
			btnStartNewGame.UseVisualStyleBackColor = true;
			// 
			// Form1
			// 
			AutoScaleMode = AutoScaleMode.None;
			ClientSize = new Size(1270, 653);
			Controls.Add(groupBox2);
			Controls.Add(groupBox1);
			Controls.Add(tableLamps);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Margin = new Padding(3, 4, 3, 4);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form1";
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Игра \"Запомни фигуру\"";
			((System.ComponentModel.ISupportInitialize)nudGlowDuration).EndInit();
			((System.ComponentModel.ISupportInitialize)nudActivationInterval).EndInit();
			((System.ComponentModel.ISupportInitialize)nudLampCount).EndInit();
			groupBox1.ResumeLayout(false);
			groupBox1.PerformLayout();
			groupBox2.ResumeLayout(false);
			groupBox2.PerformLayout();
			ResumeLayout(false);
		}

		#endregion
		private NumericUpDown nudGlowDuration;
        private NumericUpDown nudActivationInterval;
        private NumericUpDown nudLampCount;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnApplySettings;
        private Button btnChooseColor;
        private Panel pnlColor;
        private Button btnPause;
        private Button btnResetStats;
        private Label lblMissedFlashes;
        private Label lblTotalFlashes;
        private Label lblSuccessfulHits;
        private Label label6;
        private Label label5;
        private Label label4;
        private TableLayoutPanel tableLamps;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnStartNewGame;
    }
}