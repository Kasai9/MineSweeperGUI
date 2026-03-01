using System;
using System.Drawing;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class Form1 : Form
    {
        // Game logic service
        private MinesweeperService game;

        // Button grid
        private Button[,] buttons;

        // Start time for scoring
        private DateTime startTime = DateTime.Now;

        // Time bonus from reward
        private int timeBonusSeconds = 0;

        // Board settings
        private int rows = 5;
        private int cols = 5;
        private int mines = 3;

        // Game state flags
        private bool rewardAvailable = false;
        private bool gameOver = false;

        // Images
        // Image file paths
        private static string ResourceFolderPath =
            @"C:\Users\AReye\Documents\GCU School\Spring 2026\CST-301\MineSweeperGUI\Resources";

        private static string MineImagePath = System.IO.Path.Combine(ResourceFolderPath, "mine.png");
        private static string FlagImagePath = System.IO.Path.Combine(ResourceFolderPath, "flag.png");
        private static string RewardImagePath = System.IO.Path.Combine(ResourceFolderPath, "reward.png");

        // Image objects
        private Image imgMine;
        private Image imgFlag;
        private Image imgReward;

        // Constructor
        public Form1()
        {
            InitializeComponent();

            if (DesignMode)
                return;

            btnRestart.Click += btnRestart_Click;
            btnUseReward.Click += btnUseReward_Click;

            // Load images
            LoadImages();

            StartNewGame();

            // Load high score
            lblHighScoreInt.Text = HighScores.GetTopScore().ToString();
        }




        // Loads PNG images
        private void LoadImages()
        {
            try { if (System.IO.File.Exists(MineImagePath)) imgMine = Image.FromFile(MineImagePath); }
            catch { imgMine = null; }

            try { if (System.IO.File.Exists(FlagImagePath)) imgFlag = Image.FromFile(FlagImagePath); }
            catch { imgFlag = null; }

            try { if (System.IO.File.Exists(RewardImagePath)) imgReward = Image.FromFile(RewardImagePath); }
            catch { imgReward = null; }
        }

        // Starts a new game
        private void StartNewGame()
        {
            startTime = DateTime.Now;
            timeBonusSeconds = 0;

            game = new MinesweeperService(rows, cols, mines);
            buttons = new Button[rows, cols];

            rewardAvailable = false;
            gameOver = false;

            lblStatus.Text = "Game in progress";
            lblReward.Text = "Reward: Not Found";
            btnUseReward.Enabled = false;

            pnlBoard.Controls.Clear();

            BuildGridButtons();
            UpdateBoardUI(false);
        }

        // Builds grid of buttons
        private void BuildGridButtons()
        {
            int cellSize = Math.Min(pnlBoard.Width / cols, pnlBoard.Height / rows);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Button btn = new Button();

                    btn.Width = cellSize;
                    btn.Height = cellSize;
                    btn.Left = c * cellSize;
                    btn.Top = r * cellSize;

                    btn.Tag = new Point(r, c);
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    btn.Click += CellButton_Click;
                    btn.MouseDown += CellButton_MouseDown;

                    // Button image layout
                    btn.ImageAlign = ContentAlignment.MiddleCenter;
                    btn.TextAlign = ContentAlignment.MiddleCenter;

                    buttons[r, c] = btn;
                    pnlBoard.Controls.Add(btn);
                }
            }
        }

        // Handles left click on cell
        private void CellButton_Click(object sender, EventArgs e)
        {
            if (gameOver)
                return;

            Button btn = (Button)sender;
            Point p = (Point)btn.Tag;

            int r = p.X;
            int c = p.Y;

            if (game.Board.Grid[r, c].IsFlagged)
                return;

            bool hitMine = game.RevealCell(r + 1, c + 1);

            // Reward found
            if (!hitMine && game.Board.Grid[r, c].IsReward)
            {
                rewardAvailable = true;
                lblReward.Text = "Reward: Found";
                btnUseReward.Enabled = true;
                MessageBox.Show("You found a reward!");
            }

            // Mine hit
            if (hitMine)
            {
                gameOver = true;
                lblStatus.Text = "Game over";
                UpdateBoardUI(true);
                MessageBox.Show("BOOM! You hit a mine.");
                DisableGrid();
                return;
            }

            UpdateBoardUI(false);

            // Check win state
            string state = game.DetermineGameState();
            if (state == "won")
            {
                gameOver = true;
                lblStatus.Text = "You win";
                UpdateBoardUI(true);
                DisableGrid();

                using (Winner winForm = new Winner())
                {
                    if (winForm.ShowDialog(this) == DialogResult.OK)
                    {
                        string name = winForm.PlayerName;
                        if (string.IsNullOrWhiteSpace(name))
                            name = "Player";

                        int rawSeconds = (int)(DateTime.Now - startTime).TotalSeconds;
                        int seconds = Math.Max(0, rawSeconds - timeBonusSeconds);
                        int score = Math.Max(0, 1000 - (seconds * 5));

                        GameStat stat = new GameStat
                        {
                            Id = 0,
                            Name = name,
                            Score = score,
                            GameTime = DateTime.Now
                        };

                        HighScores hs = new HighScores();
                        hs.AddScore(stat, true, seconds);
                        hs.ShowDialog(this);

                        lblHighScoreInt.Text = HighScores.GetTopScore().ToString();
                    }
                }
            }
        }

        // Handles right click on cell (flag toggle)
        private void CellButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (gameOver)
                return;

            if (e.Button != MouseButtons.Right)
                return;

            Button btn = (Button)sender;
            Point p = (Point)btn.Tag;

            int r = p.X;
            int c = p.Y;

            if (game.Board.Grid[r, c].IsRevealed)
                return;

            game.ToggleFlag(r + 1, c + 1);
            UpdateBoardUI(false);
        }

        // Updates board display
        private void UpdateBoardUI(bool revealAll)
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Cell cell = game.Board.Grid[r, c];
                    Button btn = buttons[r, c];

                    if (revealAll)
                        cell.IsRevealed = true;

                    // Clear button display
                    btn.Text = "";
                    btn.Image = null;

                    if (!cell.IsRevealed)
                    {
                        // Show flag on unrevealed cells
                        if (cell.IsFlagged && imgFlag != null)
                            btn.Image = imgFlag;
                        else if (cell.IsFlagged)
                            btn.Text = "F";

                        btn.Enabled = true;
                    }
                    else
                    {
                        // Show mine/reward/number on revealed cells
                        if (cell.IsMine)
                        {
                            if (imgMine != null)
                                btn.Image = imgMine;
                            else
                                btn.Text = "*";
                        }
                        else if (cell.IsReward)
                        {
                            if (imgReward != null)
                                btn.Image = imgReward;
                            else
                                btn.Text = "$";
                        }
                        else
                        {
                            btn.Text = cell.AdjacentMines > 0 ? cell.AdjacentMines.ToString() : "";
                        }

                        btn.Enabled = false;
                    }
                }
            }
        }

        // Disables all grid buttons
        private void DisableGrid()
        {
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    buttons[r, c].Enabled = false;
                }
            }
        }

        // Uses reward bonus
        private void btnUseReward_Click(object sender, EventArgs e)
        {
            if (!rewardAvailable)
            {
                MessageBox.Show("Reward not found.");
                return;
            }

            timeBonusSeconds += 3;

            MessageBox.Show("Reward used: -3 seconds!");

            rewardAvailable = false;
            btnUseReward.Enabled = false;
            lblReward.Text = "Reward: Not Found";
        }

        // Restarts the game
        private void btnRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
            lblHighScoreInt.Text = HighScores.GetTopScore().ToString();
        }

        // Designer-generated method
        private void btnRestart_Click_1(object sender, EventArgs e)
        {
        }

        // Optional winner prompt
        private void PromptWinnerName()
        {
            using (Winner winForm = new Winner())
            {
                if (winForm.ShowDialog(this) == DialogResult.OK)
                {
                    string name = winForm.PlayerName;

                    if (string.IsNullOrWhiteSpace(name))
                        name = "Player";

                    MessageBox.Show("Winner: " + name);
                }
            }
        }

        // High score label click
        private void lblHighscore_Click(object sender, EventArgs e)
        {
        }

        // High score value label click
        private void lblHigScoreInt_Click(object sender, EventArgs e)
        {
        }
    }
}