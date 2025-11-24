namespace _2048WinFormsApp
{
    partial class UsersResultForm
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
            resultsdataGridView = new DataGridView();
            userColumn = new DataGridViewTextBoxColumn();
            countPointsColumn = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)resultsdataGridView).BeginInit();
            SuspendLayout();
            // 
            // resultsdataGridView
            // 
            resultsdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resultsdataGridView.Columns.AddRange(new DataGridViewColumn[] { userColumn, countPointsColumn });
            resultsdataGridView.Location = new Point(1, 12);
            resultsdataGridView.Name = "resultsdataGridView";
            resultsdataGridView.RowHeadersWidth = 51;
            resultsdataGridView.Size = new Size(485, 188);
            resultsdataGridView.TabIndex = 0;
            // 
            // userColumn
            // 
            userColumn.HeaderText = "пользователь";
            userColumn.MinimumWidth = 6;
            userColumn.Name = "userColumn";
            userColumn.Width = 300;
            // 
            // countPointsColumn
            // 
            countPointsColumn.HeaderText = "набранное количество очков";
            countPointsColumn.MinimumWidth = 6;
            countPointsColumn.Name = "countPointsColumn";
            countPointsColumn.Width = 125;
            // 
            // UsersResultForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(586, 249);
            Controls.Add(resultsdataGridView);
            Name = "UsersResultForm";
            Text = "UsersResultForm";
            Load += UsersResultForm_Load;
            ((System.ComponentModel.ISupportInitialize)resultsdataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView resultsdataGridView;
        private DataGridViewTextBoxColumn userColumn;
        private DataGridViewTextBoxColumn countPointsColumn;
    }
}