using System;
using System.Collections.Generic;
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

        // Default path
        public static string HighScoreFilePath =
            Path.Combine(Application.StartupPath, "C:\\Users\\AReye\\Documents\\GCU School\\Spring 2026\\CST-301\\MineSweeperGUI\\Resources\\highscores.txt");

        // Store duration for each score (seconds)
        private Dictionary<int, int> durationSecondsById = new Dictionary<int, int>();

        public HighScores()
        {
            InitializeComponent();

            SetupGrid();

            // Auto-load when the form is created
            LoadLocalFile();
            UpdateStatsUI();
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
            if (stat == null) return;

            if (stat.Id <= 0)
                stat.Id = GetNextId();

            scores.Add(stat);

            dgvScores.Refresh();
            dgvScores.ClearSelection();
            UpdateStatsUI();
        }

        // Add a new score entry (optional save)
        public void AddScore(GameStat stat, bool saveImmediately)
        {
            AddScore(stat);

            if (saveImmediately && stat != null)
            {
                AppendOneScore(stat, null);
            }
        }

        // Add a new score entry (optional save with duration)
        public void AddScore(GameStat stat, bool saveImmediately, int durationSeconds)
        {
            AddScore(stat);

            if (stat != null)
            {
                durationSecondsById[stat.Id] = Math.Max(0, durationSeconds);

                if (saveImmediately)
                {
                    AppendOneScore(stat, Math.Max(0, durationSeconds));
                }
            }
        }

        // Reload scores from local file
        public void Reload()
        {
            LoadLocalFile();
            UpdateStatsUI();
        }

        // Save newest score to local file
        public bool SaveLatest()
        {
            if (scores.Count == 0) return false;

            GameStat last = scores[scores.Count - 1];

            int? seconds = null;
            if (last != null && durationSecondsById.TryGetValue(last.Id, out int s))
                seconds = s;

            AppendOneScore(last, seconds);
            return true;
        }

        // Close button
        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Save button (append newest score to local file)
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!SaveLatest())
            {
                MessageBox.Show("No scores to save.");
                return;
            }

            MessageBox.Show("Saved.");
        }

        // Load button (loads all scores from local file)
        private void btnLoad_Click(object sender, EventArgs e)
        {
            Reload();
            MessageBox.Show("Loaded.");
        }

        private void AppendOneScore(GameStat s, int? durationSeconds)
        {
            if (s == null) return;

            // File format:
            // Old: id,name,score,gameTime
            // New: id,name,score,gameTime,durationSeconds
            string line;

            if (durationSeconds.HasValue)
                line = $"{s.Id},{s.Name},{s.Score},{s.GameTime:o},{durationSeconds.Value}";
            else
                line = $"{s.Id},{s.Name},{s.Score},{s.GameTime:o}";

            File.AppendAllLines(HighScoreFilePath, new[] { line });
        }

        private void LoadLocalFile()
        {
            scores.Clear();
            durationSecondsById.Clear();

            try
            {
                if (!File.Exists(HighScoreFilePath))
                {
                    dgvScores.ClearSelection();
                    return;
                }

                foreach (string line in File.ReadAllLines(HighScoreFilePath))
                {
                    string[] parts = line.Split(',');
                    if (parts.Length < 4) continue;

                    if (!int.TryParse(parts[0], out int id)) continue;
                    string name = parts[1];

                    if (!int.TryParse(parts[2], out int score)) continue;
                    if (!DateTime.TryParse(parts[3], out DateTime time)) continue;

                    var stat = new GameStat
                    {
                        Id = id,
                        Name = name,
                        Score = score,
                        GameTime = time
                    };

                    scores.Add(stat);

                    if (parts.Length >= 5 && int.TryParse(parts[4], out int seconds))
                    {
                        durationSecondsById[id] = Math.Max(0, seconds);
                    }
                }

                dgvScores.Refresh();
                dgvScores.ClearSelection();
            }
            catch
            {
                dgvScores.ClearSelection();
            }
        }

        // Sort by date
        private void btnSortDate_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderByDescending(s => s.GameTime).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);

            dgvScores.ClearSelection();
            UpdateStatsUI();
        }

        // Sort by score
        private void btnSortScore_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderByDescending(s => s.Score).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);

            dgvScores.ClearSelection();
            UpdateStatsUI();
        }

        // Sort by name
        private void btnSortName_Click(object sender, EventArgs e)
        {
            var sorted = scores.OrderBy(s => s.Name).ToList();
            scores.Clear();
            foreach (var s in sorted) scores.Add(s);

            dgvScores.ClearSelection();
            UpdateStatsUI();
        }

        private void dgvScores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Keep empty
        }

        // Top score
        public static int GetTopScore()
        {
            try
            {
                if (!File.Exists(HighScoreFilePath))
                    return 0;

                int best = 0;

                foreach (string line in File.ReadAllLines(HighScoreFilePath))
                {
                    string[] parts = line.Split(',');
                    if (parts.Length < 3) continue;

                    if (int.TryParse(parts[2], out int score))
                    {
                        if (score > best) best = score;
                    }
                }

                return best;
            }
            catch
            {
                return 0;
            }
        }

        // Next id
        public static int GetNextId()
        {
            try
            {
                if (!File.Exists(HighScoreFilePath))
                    return 1;

                int maxId = 0;

                foreach (string line in File.ReadAllLines(HighScoreFilePath))
                {
                    string[] parts = line.Split(',');
                    if (parts.Length < 1) continue;

                    if (int.TryParse(parts[0], out int id))
                    {
                        if (id > maxId) maxId = id;
                    }
                }

                return maxId + 1;
            }
            catch
            {
                return 1;
            }
        }

        // Average stats
        private void UpdateStatsUI()
        {
            string avgScoreText = "Average Score: 0";
            string avgTimeText = "Average Time: N/A";

            if (scores != null && scores.Count > 0)
            {
                double avgScore = scores.Average(s => s.Score);
                avgScoreText = "Average Score: " + Math.Round(avgScore, 2);

                int countWithTime = durationSecondsById.Count;
                if (countWithTime > 0)
                {
                    double avgSeconds = durationSecondsById.Values.Average();
                    avgTimeText = "Average Time: " + FormatTime((int)Math.Round(avgSeconds));
                }
            }

            SetLabelTextIfExists("lblAvgScore", avgScoreText);
            SetLabelTextIfExists("lblAvgTime", avgTimeText);
        }

        private void SetLabelTextIfExists(string labelName, string text)
        {
            try
            {
                Control[] found = Controls.Find(labelName, true);
                if (found != null && found.Length > 0)
                {
                    Label lbl = found[0] as Label;
                    if (lbl != null)
                        lbl.Text = text;
                }
            }
            catch
            {
            }
        }

        private string FormatTime(int totalSeconds)
        {
            if (totalSeconds < 0) totalSeconds = 0;

            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;

            return minutes.ToString() + ":" + seconds.ToString("D2");
        }
    }
}