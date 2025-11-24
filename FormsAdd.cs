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
    public partial class FormsAdd : Form
    {
        public FormsAdd()
        {
            InitializeComponent();
        }

        private void BoxPrenom_CheckedChanged(object sender, EventArgs e)
        {
            BoxPrenom.Checked = true;
            ListeNom.Items.Add(textBox1.Text);
        }

        private void BoxNom_CheckedChanged(object sender, EventArgs e)
        {
            BoxNom.Checked = true;
            ListeNom.Items.Add(textBox2.Text);
        }

        private void BoxDateBorn_CheckedChanged(object sender, EventArgs e)
        {
            BoxDateBorn.Checked = true;
            ListeNom.Items.Add(textBox3.Text);
        }

        private void BoxZoneBorn_CheckedChanged(object sender, EventArgs e)
        {
            BoxZoneBorn.Checked = true;
            ListeNom.Items.Add(textBox4.Text);
        }

        private void BoxTel_CheckedChanged(object sender, EventArgs e)
        {
            BoxTel.Checked = true;
            ListeNom.Items.Add(textBox5.Text);
        }

        
    }
}
