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
    public partial class Clients : Form
    {
        Fonctions Con;
        public Clients()
        {
            InitializeComponent();
            Con = new Fonctions();
            AfficherClient();
        }
        private void AfficherClient()
        {
            string Requete = "select * from ClientTbl";
            ClientListe.DataSource = Con.RecupererData(Requete);

            // Renommer les colonnes pour l'affichage
            if (ClientListe.Columns["ClNom"] != null)
                ClientListe.Columns["ClNom"].HeaderText = "NOM";

            if (ClientListe.Columns["ClId"] != null)
                ClientListe.Columns["ClId"].HeaderText = "ID";

            if (ClientListe.Columns["ClAdresse"] != null)
                ClientListe.Columns["ClAdresse"].HeaderText = "ADRESSE";

            if (ClientListe.Columns["ClPhone"] != null)
                ClientListe.Columns["ClPhone"].HeaderText = "CONTACT";

            if (ClientListe.Columns["ClPermis"] != null)
                ClientListe.Columns["ClPermis"].HeaderText = "PERMIS";


        }


        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void Clients_Load(object sender, EventArgs e)
        {

        }

        private void EnregistrerBtn_Click(object sender, EventArgs e)
        {
            if (NomCliTb.Text == "" || AdrCliTb.Text == "" || TelCliTb.Text == "" || NumPCliTb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Nom = NomCliTb.Text;
                    string Adresse = AdrCliTb.Text;
                    string Phone = TelCliTb.Text;
                    string Permis = NumPCliTb.Text;

                    string Req = "insert into ClientTbl values('{0}','{1}','{2}','{3}')";
                    Req = string.Format(Req, Nom, Adresse, Phone, Permis);
                    Con.EnvoyerData(Req);
                    AfficherClient();
                    MessageBox.Show("Client Enregistrer ! ");
                    NomCliTb.Text = "";
                    AdrCliTb.Text = "";
                    TelCliTb.Text = "";
                    NumPCliTb.Text = "";
                }
                catch (Exception Ex)
                {

                    MessageBox.Show(Ex.Message);
                }
            }
        }

        string Cle = "";
        private void ClientListe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ClientListe.Rows.Count)
            {
                NomCliTb.Text = ClientListe.Rows[e.RowIndex].Cells[1].Value.ToString();
                AdrCliTb.Text = ClientListe.Rows[e.RowIndex].Cells[2].Value.ToString();
                TelCliTb.Text = ClientListe.Rows[e.RowIndex].Cells[3].Value.ToString();
                NumPCliTb.Text = ClientListe.Rows[e.RowIndex].Cells[4].Value.ToString();
                Cle = ClientListe.Rows[e.RowIndex].Cells[0].Value.ToString();
            }
            else
            {
                Cle = "";
            }
        }

        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (NomCliTb.Text == "" || AdrCliTb.Text == "" || TelCliTb.Text == "" || NumPCliTb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else 
            {
                try
                {
                    string Nom = NomCliTb.Text;
                    string Adresse = AdrCliTb.Text;
                    string Phone = TelCliTb.Text;
                    string Permis = NumPCliTb.Text;

                    string Req = "update ClientTbl set ClNom = '{0}',ClAdresse = '{1}',ClPhone = '{2}',ClPermis = '{3}' where ClId ={4}";
                    Req = string.Format(Req, Nom, Adresse, Phone, Permis, Cle);
                    Con.EnvoyerData(Req);
                    AfficherClient();
                    MessageBox.Show("Client Modifier ! ");
                    NomCliTb.Text = "";
                    AdrCliTb.Text = "";
                    TelCliTb.Text = "";
                    NumPCliTb.Text = "";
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
                    string Req = "delete from ClientTbl where ClId ='{0}'";
                    Req = string.Format(Req, Cle);
                    Con.EnvoyerData(Req);
                    AfficherClient();
                    MessageBox.Show("Client Supprimer ! ");
                    NomCliTb.Text = "";
                    AdrCliTb.Text = "";
                    TelCliTb.Text = "";
                    NumPCliTb.Text = "";
                }
                catch (Exception Ex)
                {

                    MessageBox.Show(Ex.Message);
                }
            }
        }
        private void ClientListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < ClientListe.Rows.Count)
            {
                DataGridViewRow row = ClientListe.Rows[e.RowIndex];

                if (row.Cells[0].Value != null && row.Cells[1].Value != null &&
                    row.Cells[2].Value != null && row.Cells[3].Value != null &&
                    row.Cells[4].Value != null)
                {
                    NomCliTb.Text = row.Cells[1].Value.ToString();
                    AdrCliTb.Text = row.Cells[2].Value.ToString();
                    TelCliTb.Text = row.Cells[3].Value.ToString();
                    NumPCliTb.Text = row.Cells[4].Value.ToString();
                    Cle = row.Cells[0].Value.ToString(); // ClId
                }
                else
                {
                    Cle = "";
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ResetForm()
        {
            NomCliTb.Text = "";
            AdrCliTb.Text = "";
            TelCliTb.Text = "";
            NumPCliTb.Text = "";
            Cle = "";
        }

        private void ResetBtn_Click(object sender, EventArgs e)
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

        

        private void ResetSearchBtn_Click(object sender, EventArgs e)
        {
                SearchTb.Text = "";
                AfficherClient(); // recharge tous les clients
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string searchValue = SearchTb.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Veuillez entrer un ID ou un nom à rechercher !");
                return;
            }

            string requete;

            // Si l'utilisateur entre un nombre → recherche par ID
            int clientId;
            if (int.TryParse(searchValue, out clientId))
            {
                requete = string.Format("SELECT * FROM ClientTbl WHERE ClId = {0}", clientId);
            }
            else
            {
                // Sinon → recherche par nom (partiel)
                requete = string.Format("SELECT * FROM ClientTbl WHERE ClNom LIKE '%{0}%'", searchValue);
            }

            try
            {
                DataTable result = Con.RecupererData(requete);
                if (result.Rows.Count > 0)
                {
                    ClientListe.DataSource = result;
                }
                else
                {
                    MessageBox.Show("Aucun client trouvé !");
                    ClientListe.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void SearchTb_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }



    }
}
