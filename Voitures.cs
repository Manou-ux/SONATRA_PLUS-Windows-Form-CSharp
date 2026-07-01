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
    public partial class Voitures : Form
    {
        Fonctions Con;
        public Voitures()
        {
            InitializeComponent();
            Con = new Fonctions();
            AfficherVoiture();
        }

        private void Voitures_Load(object sender, EventArgs e)
        {

        }

        private void AfficherVoiture()
        {
            string Requete = "select * from VoitureTbl";
            VoituresListe.DataSource = Con.RecupererData(Requete);
        }

        private void EnregistrerBtn_Click(object sender, EventArgs e)
        {
            if (PlaqueTb.Text == "" || ModelTb.Text == "" || MarqueCb.SelectedIndex == -1 || PrixTb.Text == "" || StatutCb.SelectedIndex == -1)
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Plaque = PlaqueTb.Text;
                    string Marque = MarqueCb.SelectedItem.ToString();
                    string Modele = ModelTb.Text;
                    string Statut = StatutCb.SelectedItem.ToString();
                    int NbPlace = Convert.ToInt32(PrixTb.Text);

                    string Req = "insert into VoitureTbl values('{0}','{1}','{2}','{3}',{4})";
                    Req = string.Format(Req, Plaque, Marque, Modele, Statut, NbPlace);
                    Con.EnvoyerData(Req);
                    AfficherVoiture();
                    MessageBox.Show("Vehicule Enregistrer ! ");
                    MarqueCb.SelectedIndex = -1;
                    ModelTb.Text = "";
                    PlaqueTb.Text = "";
                    PrixTb.Text = "";
                    StatutCb.SelectedIndex = -1;
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        string Cle = "";

        // ✅ Utilisation de CellClick au lieu de CellContentClick
        private void VoituresListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < VoituresListe.Rows.Count)
            {
                DataGridViewRow row = VoituresListe.Rows[e.RowIndex];

                // Vérifier que toutes les cellules attendues ont des valeurs non nulles
                if (row.Cells[0].Value != null && row.Cells[1].Value != null && row.Cells[2].Value != null && row.Cells[3].Value != null && row.Cells[4].Value != null)
                {
                    PlaqueTb.Text = row.Cells[0].Value.ToString();
                    MarqueCb.Text = row.Cells[1].Value.ToString();
                    ModelTb.Text = row.Cells[2].Value.ToString();
                    StatutCb.Text = row.Cells[3].Value.ToString();
                    PrixTb.Text = row.Cells[4].Value.ToString();
                    Cle = row.Cells[0].Value.ToString(); // NumPlaque
                }
                else
                {
                    Cle = "";
                }
            }
        }

        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (Cle == "" || ModelTb.Text == "" || MarqueCb.SelectedIndex == -1 || PrixTb.Text == "" || StatutCb.SelectedIndex == -1)
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Plaque = PlaqueTb.Text;
                    string Marque = MarqueCb.SelectedItem.ToString();
                    string Modele = ModelTb.Text;
                    string Statut = StatutCb.SelectedItem.ToString();
                    int NbPlace = Convert.ToInt32(PrixTb.Text);

                    string Req = "update VoitureTbl set Marque = '{0}',Modele = '{1}',Statut = '{2}',NbPlace = {3} where NumPlaque ='{4}'";
                    Req = string.Format(Req, Marque, Modele, Statut, NbPlace, Cle);
                    Con.EnvoyerData(Req);
                    AfficherVoiture();
                    MessageBox.Show("Vehicule Modifier ! ");
                    MarqueCb.SelectedIndex = -1;
                    ModelTb.Text = "";
                    PlaqueTb.Text = "";
                    PrixTb.Text = "";
                    StatutCb.SelectedIndex = -1;
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void SupprimerBtn_Click(object sender, EventArgs e)
        {
            if (Cle == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Req = "delete from VoitureTbl where NumPlaque ='{0}'";
                    Req = string.Format(Req, Cle);
                    Con.EnvoyerData(Req);
                    AfficherVoiture();
                    MessageBox.Show("Vehicule Supprimer ! ");
                    MarqueCb.SelectedIndex = -1;
                    ModelTb.Text = "";
                    PlaqueTb.Text = "";
                    PrixTb.Text = "";
                    StatutCb.SelectedIndex = -1;
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void ResetForm()
        {
            PlaqueTb.Text = "";
            ModelTb.Text = "";
            PrixTb.Text = "";
            MarqueCb.SelectedIndex = -1;
            StatutCb.SelectedIndex = -1;
            Cle = "";
        }


        private void ActualiserBtn_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string searchValue = SearchTb.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Veuillez entrer une plaque ou un modèle à rechercher !");
                return;
            }

            string requete;

            // Si l'utilisateur entre un nombre → recherche par NbPlace
            int nbPlace;
            if (int.TryParse(searchValue, out nbPlace))
            {
                requete = string.Format("SELECT * FROM VoitureTbl WHERE NbPlace = {0}", nbPlace);
            }
            else
            {
                // Recherche par plaque ou modèle (partiel)
                requete = string.Format(
                    "SELECT * FROM VoitureTbl WHERE NumPlaque LIKE '%{0}%' OR Modele LIKE '%{0}%'",
                    searchValue
                );
            }

            try
            {
                DataTable result = Con.RecupererData(requete);
                if (result.Rows.Count > 0)
                {
                    VoituresListe.DataSource = result;
                }
                else
                {
                    MessageBox.Show("Aucune voiture trouvée !");
                    VoituresListe.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void ResetSearchBtn_Click(object sender, EventArgs e)
        {
            SearchTb.Text = "";
            AfficherVoiture(); // recharge toutes les voitures
        }
    }
}
