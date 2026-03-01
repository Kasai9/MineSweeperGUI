using System;
using System.Windows.Forms;

namespace MineSweeperGUI
{
    public partial class Winner : Form
    {
        // Constructor
        public Winner()
        {
            InitializeComponent();
        }

        // Returns the name entered by the player
        public string PlayerName
        {
            get { return txtName.Text.Trim(); }
        }

        // OK button click
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Cancel button click
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Text changed event for name input
        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
