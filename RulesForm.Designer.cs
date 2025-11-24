namespace _2048WinFormsApp
{
    partial class RulesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            rulesTextBox = new TextBox();
            playButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // rulesTextBox
            // 
            rulesTextBox.BackColor = SystemColors.ControlLightLight;
            rulesTextBox.BorderStyle = BorderStyle.None;
            rulesTextBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            rulesTextBox.Location = new Point(27, 12);
            rulesTextBox.Multiline = true;
            rulesTextBox.Name = "rulesTextBox";
            rulesTextBox.ReadOnly = true;
            rulesTextBox.ScrollBars = ScrollBars.Both;
            rulesTextBox.Size = new Size(761, 389);
            rulesTextBox.TabIndex = 0;
            rulesTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // playButton
            // 
            playButton.BackColor = Color.Lime;
            playButton.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            playButton.Location = new Point(573, 407);
            playButton.Name = "playButton";
            playButton.Size = new Size(141, 62);
            playButton.TabIndex = 1;
            playButton.Text = "Играть!";
            playButton.UseVisualStyleBackColor = false;
            playButton.Click += PlayButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.FromArgb(128, 255, 255);
            exitButton.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            exitButton.Location = new Point(58, 407);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(142, 62);
            exitButton.TabIndex = 2;
            exitButton.Text = "Выход";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += ExitButton_Click;
            // 
            // RulesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 533);
            Controls.Add(exitButton);
            Controls.Add(playButton);
            Controls.Add(rulesTextBox);
            Name = "RulesForm";
            Text = "RulesForm";
            Load += RulesForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private TextBox rulesTextBox;
        private Button playButton;
        private Button exitButton;
    }
}
