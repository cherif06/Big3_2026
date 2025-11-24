using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BIG3_2026
{
    public partial class frmComboBox : Form
    {
        public frmComboBox()
        {
            InitializeComponent();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            cbbVille.Items.Add(cbbVille.Text);
            cbbVille.Text = string.Empty;
            cbbVille.Focus();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            cbbVille.Items.Remove(cbbVille.SelectedItem);
        }

        private void btnToutSupprimer_Click(object sender, EventArgs e)
        {
            cbbVille.Items.Clear();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
