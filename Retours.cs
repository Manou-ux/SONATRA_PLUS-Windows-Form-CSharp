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
    public partial class Retours : Form
    {
        Fonctions Con;
        public Retours()
        {
            InitializeComponent();
            Con = new Fonctions();
            AfficherRetour();
        }
        private void AfficherRetour()
        {
            string Requete = "select * from RetourTbl";
            RetourListe.DataSource = Con.RecupererData(Requete);
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void Retours_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'locationVoitureBDDataSet3.LocationTbl' table. You can move, or remove it, as needed.
            this.locationTblTableAdapter.Fill(this.locationVoitureBDDataSet3.LocationTbl);

        }
        string Cle = "";
        private void RetourListe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < RetourListe.Rows.Count)
            {
                LocationCb.Text = RetourListe.Rows[e.RowIndex].Cells[1].Value.ToString();
                RetourDt.Text = RetourListe.Rows[e.RowIndex].Cells[2].Value.ToString();
                RetardTb.Text = RetourListe.Rows[e.RowIndex].Cells[3].Value.ToString();
                PenaliteTb.Text = RetourListe.Rows[e.RowIndex].Cells[4].Value.ToString();
                Cle = RetourListe.Rows[e.RowIndex].Cells[0].Value.ToString();
            }
            else
            {
                Cle = "";
            }
        }

        private void EnregistrerBtn_Click(object sender, EventArgs e)
        {
            if (LocationCb.SelectedIndex == -1 || RetardTb.Text == "" || PenaliteTb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Location = LocationCb.SelectedValue.ToString();
                    string DateRetour = RetourDt.Value.ToString();
                    int Retard = Convert.ToInt32(RetardTb.Text);
                    int Penalite = Convert.ToInt32(PenaliteTb.Text);

                    string Req = "insert into RetourTbl values('{0}','{1}',{2},{3})";
                    Req = string.Format(Req, Location, DateRetour, Retard, Penalite);
                    Con.EnvoyerData(Req);
                    AfficherRetour();
                    MessageBox.Show("Retour Enregistrer ! ");
                    LocationCb.SelectedIndex = -1;
                    RetardTb.Text = "";
                    PenaliteTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (LocationCb.SelectedIndex == -1 || RetardTb.Text == "" || PenaliteTb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Location = LocationCb.SelectedValue.ToString();
                    string DateRetour = RetourDt.Value.ToString();
                    int Retard = Convert.ToInt32(RetardTb.Text);
                    int Penalite = Convert.ToInt32(PenaliteTb.Text);

                    string Req = "update RetourTbl set Location ='{0}',DateRetour = '{1}',  Retard = {2}, Penalite = {3} where RetId = {4}";
                    Req = string.Format(Req, Location, DateRetour, Retard, Penalite, Cle);
                    Con.EnvoyerData(Req);
                    AfficherRetour();
                    MessageBox.Show("Retour Modifier ! ");
                    LocationCb.SelectedIndex = -1;
                    RetardTb.Text = "";
                    PenaliteTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void SupprimerBtn_Click(object sender, EventArgs e)
        {
            if (LocationCb.SelectedIndex == -1 || RetardTb.Text == "" || PenaliteTb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {


                    string Req = "delete from RetourTbl where RetId ='{0}'";
                    Req = string.Format(Req, Cle);
                    Con.EnvoyerData(Req);
                    AfficherRetour();
                    MessageBox.Show("Retour Supprimer ! ");
                    LocationCb.SelectedIndex = -1;
                    RetardTb.Text = "";
                    PenaliteTb.Text = "";
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
    }
}
