namespace _2048WinFormsApp
{
    partial class StartForm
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
            label1 = new Label();
            okButton = new Button();
            cancelButton = new Button();
            userNameTextBox = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 192, 255);
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(110, 66);
            label1.Name = "label1";
            label1.Size = new Size(224, 31);
            label1.TabIndex = 0;
            label1.Text = "Введите ваше имя:";
            // 
            // okButton
            // 
            okButton.BackColor = Color.FromArgb(255, 192, 255);
            okButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            okButton.Location = new Point(270, 325);
            okButton.Name = "okButton";
            okButton.Size = new Size(143, 72);
            okButton.TabIndex = 1;
            okButton.Text = "ОК";
            okButton.UseVisualStyleBackColor = false;
            okButton.Click += okButton_Click;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(255, 192, 255);
            cancelButton.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cancelButton.Location = new Point(53, 327);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(135, 70);
            cancelButton.TabIndex = 2;
            cancelButton.Text = "Отмена";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += cancelButton_Click;
            // 
            // userNameTextBox
            // 
            userNameTextBox.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            userNameTextBox.Location = new Point(110, 171);
            userNameTextBox.Name = "userNameTextBox";
            userNameTextBox.Size = new Size(245, 38);
            userNameTextBox.TabIndex = 3;
            userNameTextBox.KeyDown += userNameTextBox_KeyDown;
            // 
            // StartForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(466, 450);
            Controls.Add(userNameTextBox);
            Controls.Add(cancelButton);
            Controls.Add(okButton);
            Controls.Add(label1);
            Name = "StartForm";
            Text = "StartForm";
            Load += StartForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button okButton;
        private Button cancelButton;
        private TextBox userNameTextBox;
    }
}
