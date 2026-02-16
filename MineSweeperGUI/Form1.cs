using System;
using System.Drawing;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class Form1 : Form
    {
        private MinesweeperService game;
        private Button[,] buttons;

        private DateTime startTime = DateTime.Now;
        private static int nextId = 1;

        private int rows = 5;
        private int cols = 5;
        private int mines = 3;

        private bool rewardAvailable = false;
        private bool gameOver = false;

        public Form1()
        {
            InitializeComponent();

            if (DesignMode)
                return;

            btnRestart.Click += btnRestart_Click;
            btnUseReward.Click += btnUseReward_Click;

            StartNewGame();
        }

        private void StartNewGame()
        {
            // Reset timer for scoring each new game
            startTime = DateTime.Now;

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

                    buttons[r, c] = btn;
                    pnlBoard.Controls.Add(btn);
                }
            }
        }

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

            if (!hitMine && game.Board.Grid[r, c].IsReward)
            {
                rewardAvailable = true;
                lblReward.Text = "Reward: Found";
                btnUseReward.Enabled = true;
                MessageBox.Show("You won 100 coins!");
            }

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

                        int seconds = (int)(DateTime.Now - startTime).TotalSeconds;
                        int score = Math.Max(0, 1000 - (seconds * 5));

                        GameStat stat = new GameStat
                        {
                            Id = nextId,
                            Name = name,
                            Score = score,
                            GameTime = DateTime.Now
                        };

                        nextId++;

                        HighScores hs = new HighScores();
                        hs.AddScore(stat);
                        hs.ShowDialog(this);
                    }
                }
            }
        }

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

                    if (!cell.IsRevealed)
                    {
                        btn.Text = cell.IsFlagged ? "F" : "";
                        btn.Enabled = true;
                    }
                    else
                    {
                        if (cell.IsMine)
                            btn.Text = "*";
                        else if (cell.IsReward)
                            btn.Text = "$";
                        else
                            btn.Text = cell.AdjacentMines > 0 ? cell.AdjacentMines.ToString() : "";

                        btn.Enabled = false;
                    }
                }
            }
        }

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

        private void btnUseReward_Click(object sender, EventArgs e)
        {
            if (!rewardAvailable)
            {
                MessageBox.Show("Reward not found.");
                return;
            }

            MessageBox.Show("You won 100 coins!");

            rewardAvailable = false;
            btnUseReward.Enabled = false;
            lblReward.Text = "Reward: Not Found";
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        // Keep if your Designer generated it (do not wire it)
        private void btnRestart_Click_1(object sender, EventArgs e)
        {
        }

        // Keep if you want it (not used right now)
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
    }
}
