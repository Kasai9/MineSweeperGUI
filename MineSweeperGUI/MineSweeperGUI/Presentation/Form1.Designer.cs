namespace MineSweeperGUI
{
    partial class Form1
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
            pnlBoard = new Panel();
            lblReward = new Label();
            btnUseReward = new Button();
            btnRestart = new Button();
            lblStatus = new Label();
            lblHighscore = new Label();
            lblHighScoreInt = new Label();
            SuspendLayout();
            // 
            // pnlBoard
            // 
            pnlBoard.BorderStyle = BorderStyle.FixedSingle;
            pnlBoard.Location = new Point(373, 27);
            pnlBoard.Name = "pnlBoard";
            pnlBoard.Size = new Size(689, 790);
            pnlBoard.TabIndex = 0;
            // 
            // lblReward
            // 
            lblReward.AutoSize = true;
            lblReward.Location = new Point(67, 720);
            lblReward.Name = "lblReward";
            lblReward.Size = new Size(218, 32);
            lblReward.TabIndex = 1;
            lblReward.Text = "Reward: Not Found";
            // 
            // btnUseReward
            // 
            btnUseReward.Enabled = false;
            btnUseReward.Location = new Point(89, 766);
            btnUseReward.Name = "btnUseReward";
            btnUseReward.Size = new Size(145, 45);
            btnUseReward.TabIndex = 2;
            btnUseReward.Text = "Use Reward";
            btnUseReward.UseVisualStyleBackColor = true;
            // 
            // btnRestart
            // 
            btnRestart.Location = new Point(92, 586);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(142, 47);
            btnRestart.TabIndex = 3;
            btnRestart.Text = "Restart";
            btnRestart.UseVisualStyleBackColor = true;
            btnRestart.Click += btnRestart_Click_1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(61, 538);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(201, 32);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Game in progress";
            // 
            // lblHighscore
            // 
            lblHighscore.AutoSize = true;
            lblHighscore.Location = new Point(93, 27);
            lblHighscore.Name = "lblHighscore";
            lblHighscore.Size = new Size(141, 32);
            lblHighscore.TabIndex = 5;
            lblHighscore.Text = "HIGHSCORE";
            lblHighscore.Click += lblHighscore_Click;
            // 
            // lblHighScoreInt
            // 
            lblHighScoreInt.AutoSize = true;
            lblHighScoreInt.Location = new Point(120, 59);
            lblHighScoreInt.Name = "lblHighScoreInt";
            lblHighScoreInt.Size = new Size(79, 32);
            lblHighScoreInt.TabIndex = 6;
            lblHighScoreInt.Text = "00000";
            lblHighScoreInt.Click += lblHigScoreInt_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1427, 892);
            Controls.Add(lblHighScoreInt);
            Controls.Add(lblHighscore);
            Controls.Add(lblStatus);
            Controls.Add(btnRestart);
            Controls.Add(btnUseReward);
            Controls.Add(lblReward);
            Controls.Add(pnlBoard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MineSweeper";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlBoard;
        private Label lblReward;
        private Button btnUseReward;
        private Button btnRestart;
        private Label lblStatus;
        private Label lblHighscore;
        private Label lblHighScoreInt;
    }
}
