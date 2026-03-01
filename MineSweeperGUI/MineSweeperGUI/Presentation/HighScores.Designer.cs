namespace MineSweeperGUI
{
    partial class HighScores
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
            dgvScores = new DataGridView();
            btnSave = new Button();
            btnLoad = new Button();
            btnSortName = new Button();
            btnSortScore = new Button();
            btnSortDate = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
            SuspendLayout();
            // 
            // dgvScores
            // 
            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScores.Dock = DockStyle.Bottom;
            dgvScores.Location = new Point(0, 113);
            dgvScores.Name = "dgvScores";
            dgvScores.ReadOnly = true;
            dgvScores.RowHeadersWidth = 82;
            dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScores.Size = new Size(834, 592);
            dgvScores.TabIndex = 0;
            dgvScores.CellContentClick += dgvScores_CellContentClick;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(548, 17);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 46);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(452, 17);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 46);
            btnLoad.TabIndex = 3;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSortName
            // 
            btnSortName.Location = new Point(12, -8);
            btnSortName.Name = "btnSortName";
            btnSortName.Size = new Size(107, 87);
            btnSortName.TabIndex = 4;
            btnSortName.Text = "Sort by Name";
            btnSortName.UseVisualStyleBackColor = true;
            btnSortName.Click += btnSortName_Click;
            // 
            // btnSortScore
            // 
            btnSortScore.Location = new Point(125, -7);
            btnSortScore.Name = "btnSortScore";
            btnSortScore.Size = new Size(110, 86);
            btnSortScore.TabIndex = 5;
            btnSortScore.Text = "Sort by Score";
            btnSortScore.UseVisualStyleBackColor = true;
            btnSortScore.Click += btnSortScore_Click;
            // 
            // btnSortDate
            // 
            btnSortDate.Location = new Point(241, 1);
            btnSortDate.Name = "btnSortDate";
            btnSortDate.Size = new Size(111, 78);
            btnSortDate.TabIndex = 6;
            btnSortDate.Text = "Sort by Date";
            btnSortDate.UseVisualStyleBackColor = true;
            btnSortDate.Click += btnSortDate_Click;
            // 
            // btnClose
            // 
            btnClose.Location = new Point(711, 13);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(89, 46);
            btnClose.TabIndex = 7;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // HighScores
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(834, 705);
            Controls.Add(btnClose);
            Controls.Add(btnSortDate);
            Controls.Add(btnSortScore);
            Controls.Add(btnSortName);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(dgvScores);
            Name = "HighScores";
            StartPosition = FormStartPosition.CenterParent;
            Text = "High Scores";
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvScores;
        private Button btnSave;
        private Button btnLoad;
        private Button btnSortName;
        private Button btnSortScore;
        private Button btnSortDate;
        private Button btnClose;
    }
}