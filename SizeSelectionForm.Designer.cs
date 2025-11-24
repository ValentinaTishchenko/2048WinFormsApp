namespace _2048WinFormsApp
{
    partial class SizeSelectionForm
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
            sizeComboBox = new ComboBox();
            cancelButton = new Button();
            okButton = new Button();
            label = new Label();
            SuspendLayout();
            // 
            // sizeComboBox
            // 
            sizeComboBox.FormattingEnabled = true;
            sizeComboBox.Location = new Point(98, 90);
            sizeComboBox.Name = "sizeComboBox";
            sizeComboBox.Size = new Size(151, 28);
            sizeComboBox.TabIndex = 0;
            // 
            // cancelButton
            // 
            cancelButton.BackColor = Color.FromArgb(255, 192, 255);
            cancelButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            cancelButton.Location = new Point(37, 183);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(94, 56);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "Выход";
            cancelButton.UseVisualStyleBackColor = false;
            cancelButton.Click += cancelButton_Click;
            // 
            // okButton
            // 
            okButton.BackColor = Color.FromArgb(255, 192, 255);
            okButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            okButton.Location = new Point(228, 182);
            okButton.Name = "okButton";
            okButton.Size = new Size(94, 59);
            okButton.TabIndex = 2;
            okButton.Text = "ОК";
            okButton.UseVisualStyleBackColor = false;
            okButton.Click += okButton_Click;
            // 
            // label
            // 
            label.AutoSize = true;
            label.BackColor = Color.FromArgb(255, 192, 255);
            label.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label.ForeColor = Color.Black;
            label.Location = new Point(37, 23);
            label.Name = "label";
            label.Size = new Size(272, 31);
            label.TabIndex = 3;
            label.Text = "Выберите размер поля";
            // 
            // SizeSelectionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(385, 289);
            Controls.Add(label);
            Controls.Add(okButton);
            Controls.Add(cancelButton);
            Controls.Add(sizeComboBox);
            Name = "SizeSelectionForm";
            Text = "SizeSelectionForm";
            Load += SizeSelectionForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox sizeComboBox;
        private Button cancelButton;
        private Button okButton;
        private Label label;
    }
}