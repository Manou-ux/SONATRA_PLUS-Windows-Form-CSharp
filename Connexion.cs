using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LocationVoiture
{
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
        }

        private void SeConnecterBtn_Click(object sender, EventArgs e)
        {
            if (NomTb.Text == "" || PassTb.Text == "")
            {
                MessageBox.Show("Information Incomplete !");
            }
            else{
                if (NomTb.Text == "admin" && PassTb.Text == "1234")
                {
                    Menu Obj = new Menu();
                    Obj.Show();
                    this.Hide();
                }else
                {
                    MessageBox.Show("Information Incorrecte !");
                    NomTb.Text = "";
                    PassTb.Text = "";
                }
            }
        }

        private void QuitterBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void QuitterLbl_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
