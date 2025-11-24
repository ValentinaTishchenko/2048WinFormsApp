namespace _2048WinFormsApp
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            toolStripMenuItem = new ToolStripMenuItem();
            startOverToolStripMenuItem = new ToolStripMenuItem();
            viewRulesToolStripMenuItem = new ToolStripMenuItem();
            viewResultsToolStripMenuItem = new ToolStripMenuItem();
            выборРазмераПоляToolStripMenuItem = new ToolStripMenuItem();
            exitGameToolStripMenuItem = new ToolStripMenuItem();
            recordLabel = new Label();
            currentAccountLabel = new Label();
            bestResultlabel = new Label();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { toolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(657, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // toolStripMenuItem
            // 
            toolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { startOverToolStripMenuItem, viewRulesToolStripMenuItem, viewResultsToolStripMenuItem, выборРазмераПоляToolStripMenuItem, exitGameToolStripMenuItem });
            toolStripMenuItem.Name = "toolStripMenuItem";
            toolStripMenuItem.Size = new Size(65, 24);
            toolStripMenuItem.Text = "Меню";
            // 
            // startOverToolStripMenuItem
            // 
            startOverToolStripMenuItem.Name = "startOverToolStripMenuItem";
            startOverToolStripMenuItem.Size = new Size(278, 26);
            startOverToolStripMenuItem.Text = "Начать сначала";
            startOverToolStripMenuItem.Click += StartOverToolStripMenuItem_Click;
            // 
            // viewRulesToolStripMenuItem
            // 
            viewRulesToolStripMenuItem.Name = "viewRulesToolStripMenuItem";
            viewRulesToolStripMenuItem.Size = new Size(278, 26);
            viewRulesToolStripMenuItem.Text = "Посмотреть правила игры";
            viewRulesToolStripMenuItem.Click += viewRulesToolStripMenuItem_Click;
            // 
            // viewResultsToolStripMenuItem
            // 
            viewResultsToolStripMenuItem.Name = "viewResultsToolStripMenuItem";
            viewResultsToolStripMenuItem.Size = new Size(278, 26);
            viewResultsToolStripMenuItem.Text = "Посмотреть результаты";
            viewResultsToolStripMenuItem.Click += viewResultsToolStripMenuItem_Click;
            // 
            // выборРазмераПоляToolStripMenuItem
            // 
            выборРазмераПоляToolStripMenuItem.Name = "выборРазмераПоляToolStripMenuItem";
            выборРазмераПоляToolStripMenuItem.Size = new Size(278, 26);
            выборРазмераПоляToolStripMenuItem.Text = "Выбор размера поля";
            выборРазмераПоляToolStripMenuItem.Click += changeSizeToolStripMenuItem_Click;
            // 
            // exitGameToolStripMenuItem
            // 
            exitGameToolStripMenuItem.Name = "exitGameToolStripMenuItem";
            exitGameToolStripMenuItem.Size = new Size(278, 26);
            exitGameToolStripMenuItem.Text = "Выход ";
            exitGameToolStripMenuItem.Click += ExitGameToolStripMenuItem_Click;
            // 
            // recordLabel
            // 
            recordLabel.AutoSize = true;
            recordLabel.BackColor = Color.FromArgb(192, 0, 192);
            recordLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            recordLabel.Location = new Point(235, 28);
            recordLabel.Name = "recordLabel";
            recordLabel.Size = new Size(81, 28);
            recordLabel.TabIndex = 1;
            recordLabel.Text = "Рекорд";
            // 
            // currentAccountLabel
            // 
            currentAccountLabel.AutoSize = true;
            currentAccountLabel.BackColor = Color.FromArgb(255, 192, 255);
            currentAccountLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            currentAccountLabel.Location = new Point(12, 28);
            currentAccountLabel.Name = "currentAccountLabel";
            currentAccountLabel.Size = new Size(135, 28);
            currentAccountLabel.TabIndex = 2;
            currentAccountLabel.Text = "Ваши баллы";
            currentAccountLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // bestResultlabel
            // 
            bestResultlabel.AutoSize = true;
            bestResultlabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            bestResultlabel.Location = new Point(340, 28);
            bestResultlabel.Name = "bestResultlabel";
            bestResultlabel.Size = new Size(27, 31);
            bestResultlabel.TabIndex = 3;
            bestResultlabel.Text = "0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(657, 402);
            Controls.Add(bestResultlabel);
            Controls.Add(currentAccountLabel);
            Controls.Add(recordLabel);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            Text = "2048";
            Load += MainForm_Load;
            KeyDown += MainForm_KeyDown;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem toolStripMenuItem;
        private ToolStripMenuItem startOverToolStripMenuItem;
        private ToolStripMenuItem viewRulesToolStripMenuItem;
        private ToolStripMenuItem viewResultsToolStripMenuItem;
        private ToolStripMenuItem exitGameToolStripMenuItem;
        private Label recordLabel;
        private Label currentAccountLabel;
        private Label bestResultlabel;
        private ToolStripMenuItem выборРазмераПоляToolStripMenuItem;
    }
}

