using System;

namespace MineSweeperGUI
{
    public class GameStat
    {
        // Unique id for each score entry
        public int Id { get; set; }

        // Player name
        public string Name { get; set; }

        // Player score
        public int Score { get; set; }

        // When the game was completed
        public DateTime GameTime { get; set; }
    }
}
