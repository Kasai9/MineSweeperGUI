using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class HighScores : Form
    {
        private BindingList<GameStat> scores = new BindingList<GameStat>();
        private BindingSource bs = new BindingSource();

        // Local file in the same folder as the app exe
        private string localPath = Path.Combine(Application.StartupPath, "highscores.txt");

        public HighScores()
        {
            InitializeComponent();

            SetupGrid();

            // Auto-load when the form is created
            LoadLocalFile();
        }

        // Grid setup
        private void SetupGrid()
        {
            bs.DataSource = scores;

            dgvScores.DataSource = null;
            dgvScores.Columns.Clear();
            dgvScores.AutoGenerateColumns = true;

            dgvScores.ReadOnly = true;
            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvScores.DataSource = bs;
            dgvScores.ClearSelection();
        }

        // Add a new score entry (adds a new row)
        public void AddScore(GameStat stat)
        {
            scores.Add(stat);
            dgvScores.Refresh();
            dgvScores.ClearSelection();
        }

        // Close button
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Save button (append newest score to local file)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (scores.Count == 0)
            {
                MessageBox.Show("No scores to save.");
                return;
            }

            GameStat last = scores[scores.Count - 1];
            AppendOneScore(last);

            MessageBox.Show("Saved.");
        }

        // Load button (loads all scores from local file)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadLocalFile();
            MessageBox.Show("Loaded.");
        }

        private void AppendOneScore(GameStat s)
        {
            string line = $"{s.Id},{s.Name},{s.Score},{s.GameTime:o}";
            File.AppendAllLines(localPath, new[] { line });
        }

        private void LoadLocalFile()
        {
            scores.Clear();

            if (!File.Exists(localPath))
            {
                dgvScores.ClearSelection();
                return;
            }

            foreach (string line in File.ReadAllLines(localPath))
            {
                string[] parts = line.Split(',');
                if (parts.Length != 4) continue;

                if (!int.TryParse(parts[0], out int id)) continue;
                string name = parts[1];
                if (!int.TryParse(parts[2], out int score)) continue;
                if (!DateTime.TryParse(parts[3], out DateTime time)) continue;

                scores.Add(new GameStat
                {
                    Id = id,
                    Name = name,
                    Score = score,
                    GameTime = time
                });
            }

            dgvScores.Refresh();
            dgvScores.ClearSelection();
        }

        // Sort by date
        private void btnSortDate_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderByDescending(s => s.GameTime).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);
            dgvScores.ClearSelection();
        }

        // Sort by score
        private void btnSortScore_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderByDescending(s => s.Score).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);
            dgvScores.ClearSelection();
        }

        // Sort by name
        private void btnSortName_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderBy(s => s.Name).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);
            dgvScores.ClearSelection();
        }

        private void dgvScores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Keep empty
        }
    }
}
