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
    public partial class TrajetForm : Form
    {
        Fonctions Con;
        public TrajetForm()
        {
            InitializeComponent();
            Con = new Fonctions();
            LoadClients();
            LoadVoitures();
            AfficherTrajet();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (VilleDepartTb.Text == "" || VilleArriveeTb.Text == "" || PrixPlaceTb.Text == ""
                || NumPlaqueCb.SelectedIndex == -1 || ClientCb.SelectedIndex == -1)
            {
                MessageBox.Show("Information Incomplète !");
            }
            else
            {
                try
                {
                    string villeDepart = VilleDepartTb.Text;
                    string villeArrivee = VilleArriveeTb.Text;
                    string dateDepart = DateDepartDtp.Value.ToString("yyyy-MM-dd");
                    string heureDepart = HeureDepartDtp.Value.ToString("HH:mm");
                    string prixPlace = PrixPlaceTb.Text;
                    string numPlaque = NumPlaqueCb.SelectedValue.ToString();
                    string clId = ClientCb.SelectedValue.ToString();

                    string Req = "INSERT INTO TrajetTbl (villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, NumPlaque, ClId) " +
                                 "VALUES('{0}','{1}','{2}','{3}',{4},'{5}',{6})";
                    Req = string.Format(Req, villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, numPlaque, clId);
                    Con.EnvoyerData(Req);

                    AfficherTrajet();
                    MessageBox.Show("Trajet Enregistré !");

                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }


        // Charger Clients dans le ComboBox
        private void LoadClients()
        {
            try
            {
                string Req = "SELECT ClId, ClNom FROM ClientTbl";
                DataTable dt = Con.RecupererData(Req); // méthode de Con qui retourne un DataTable
                ClientCb.DataSource = dt;
                ClientCb.DisplayMember = "ClNom";
                ClientCb.ValueMember = "ClId";
                ClientCb.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Charger Voitures dans le ComboBox
        private void LoadVoitures()
        {
            try
            {
                string Req = "SELECT NumPlaque FROM VoitureTbl";
                DataTable dt = Con.RecupererData(Req);
                NumPlaqueCb.DataSource = dt;
                NumPlaqueCb.DisplayMember = "NumPlaque";
                NumPlaqueCb.ValueMember = "NumPlaque";
                NumPlaqueCb.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Afficher Trajets
        private void AfficherTrajet()
        {
            try
            {
                string Req = "SELECT * FROM TrajetTbl";
                DataTable dt = Con.RecupererData(Req);
                TrajetDgv.DataSource = dt;

                // Renommer les colonnes pour l'affichage
                if (TrajetDgv.Columns["prixPlace"] != null)
                    TrajetDgv.Columns["prixPlace"].HeaderText = "Prix (Ar)";

                if (TrajetDgv.Columns["ClId"] != null)
                    TrajetDgv.Columns["ClId"].HeaderText = "Id Chauffeur";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // Ajouter un Trajet
        private void AjouterBtn_Click(object sender, EventArgs e)
        {
            if (VilleDepartTb.Text == "" || VilleArriveeTb.Text == "" || PrixPlaceTb.Text == ""
                || NumPlaqueCb.SelectedIndex == -1 || ClientCb.SelectedIndex == -1)
            {
                MessageBox.Show("Information Incomplète !");
            }
            else
            {
                try
                {
                    string villeDepart = VilleDepartTb.Text;
                    string villeArrivee = VilleArriveeTb.Text;
                    string dateDepart = DateDepartDtp.Value.ToString("yyyy-MM-dd");
                    string heureDepart = HeureDepartDtp.Value.ToString("HH:mm");
                    string prixPlace = PrixPlaceTb.Text;
                    string numPlaque = NumPlaqueCb.SelectedValue.ToString();
                    string clId = ClientCb.SelectedValue.ToString();

                    string Req = "INSERT INTO TrajetTbl (villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, NumPlaque, ClId) " +
                                 "VALUES('{0}','{1}','{2}','{3}',{4},'{5}',{6})";

                    Req = string.Format(Req, villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, numPlaque, clId);
                    Con.EnvoyerData(Req);
                    AfficherTrajet();
                    MessageBox.Show("Trajet Enregistré !");

                    // Réinitialiser champs
                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Modifier un Trajet
        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (IdTrajetTb.Text == "")
            {
                MessageBox.Show("Sélectionnez un trajet à modifier !");
            }
            else
            {
                try
                {
                    string villeDepart = VilleDepartTb.Text;
                    string villeArrivee = VilleArriveeTb.Text;
                    string dateDepart = DateDepartDtp.Value.ToString("yyyy-MM-dd");
                    string heureDepart = HeureDepartDtp.Value.ToString("HH:mm");
                    string prixPlace = PrixPlaceTb.Text;
                    string numPlaque = NumPlaqueCb.SelectedValue.ToString();
                    string clId = ClientCb.SelectedValue.ToString();
                    string idTrajet = IdTrajetTb.Text;

                    string Req = "UPDATE TrajetTbl SET villeDepart='{0}', villeArrivee='{1}', dateDepart='{2}', " +
                                 "heureDepart='{3}', prixPlace={4}, NumPlaque='{5}', ClId={6} WHERE idTrajet={7}";

                    Req = string.Format(Req, villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, numPlaque, clId, idTrajet);
                    Con.EnvoyerData(Req);
                    AfficherTrajet();
                    MessageBox.Show("Trajet Modifié !");

                    // Réinitialiser champs
                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    IdTrajetTb.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Supprimer un Trajet
        private void SupprimerBtn_Click(object sender, EventArgs e)
        {
            if (IdTrajetTb.Text == "")
            {
                MessageBox.Show("Sélectionnez un trajet à supprimer !");
            }
            else
            {
                try
                {
                    string Req = "DELETE FROM TrajetTbl WHERE idTrajet=" + IdTrajetTb.Text;
                    Con.EnvoyerData(Req);
                    AfficherTrajet();
                    MessageBox.Show("Trajet Supprimé !");

                    // Réinitialiser champs
                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    IdTrajetTb.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Remplir les champs lorsqu’on clique sur une ligne
        private void TrajetDgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = TrajetDgv.Rows[e.RowIndex];
                IdTrajetTb.Text = row.Cells["idTrajet"].Value.ToString();
                VilleDepartTb.Text = row.Cells["villeDepart"].Value.ToString();
                VilleArriveeTb.Text = row.Cells["villeArrivee"].Value.ToString();
                DateDepartDtp.Value = Convert.ToDateTime(row.Cells["dateDepart"].Value);
                HeureDepartDtp.Value = DateTime.Today.Add((TimeSpan)row.Cells["heureDepart"].Value);
                PrixPlaceTb.Text = row.Cells["prixPlace"].Value.ToString();
                NumPlaqueCb.SelectedValue = row.Cells["NumPlaque"].Value.ToString();
                ClientCb.SelectedValue = row.Cells["ClId"].Value.ToString();
            }
        }

        // Afficher Button
        private void AfficherBtn_Click(object sender, EventArgs e)
        {
            AfficherTrajet();
        }
        private void TrajetForm_Load(object sender, EventArgs e)
        {
            // Ici on peut charger les données au démarrage du formulaire
            AfficherTrajet();
        }

        private void ModifierBtn_Click_1(object sender, EventArgs e)
        {
            if (IdTrajetTb.Text == "")
            {
                MessageBox.Show("Sélectionnez un trajet à modifier !");
            }
            else
            {
                try
                {
                    string villeDepart = VilleDepartTb.Text;
                    string villeArrivee = VilleArriveeTb.Text;
                    string dateDepart = DateDepartDtp.Value.ToString("yyyy-MM-dd");
                    string heureDepart = HeureDepartDtp.Value.ToString("HH:mm");
                    string prixPlace = PrixPlaceTb.Text;
                    string numPlaque = NumPlaqueCb.SelectedValue.ToString();
                    string clId = ClientCb.SelectedValue.ToString();
                    string idTrajet = IdTrajetTb.Text;

                    string Req = "UPDATE TrajetTbl SET villeDepart='{0}', villeArrivee='{1}', dateDepart='{2}', " +
                                 "heureDepart='{3}', prixPlace={4}, NumPlaque='{5}', ClId={6} WHERE idTrajet={7}";

                    Req = string.Format(Req, villeDepart, villeArrivee, dateDepart, heureDepart, prixPlace, numPlaque, clId, idTrajet);
                    Con.EnvoyerData(Req);
                    AfficherTrajet();
                    MessageBox.Show("Trajet Modifié !");

                    // Réinitialiser champs
                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    IdTrajetTb.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void AfficherBtn_Click_1(object sender, EventArgs e)
        {
            AfficherTrajet();
        }

        private void SupprimerBtn_Click_1(object sender, EventArgs e)
        {
            if (IdTrajetTb.Text == "")
            {
                MessageBox.Show("Sélectionnez un trajet à supprimer !");
            }
            else
            {
                try
                {
                    string Req = "DELETE FROM TrajetTbl WHERE idTrajet=" + IdTrajetTb.Text;
                    Con.EnvoyerData(Req);
                    AfficherTrajet();
                    MessageBox.Show("Trajet Supprimé !");

                    // Réinitialiser champs
                    VilleDepartTb.Text = "";
                    VilleArriveeTb.Text = "";
                    PrixPlaceTb.Text = "";
                    NumPlaqueCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    IdTrajetTb.Text = "";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void ResetForm()
        {
            VilleDepartTb.Text = "";
            VilleArriveeTb.Text = "";
            PrixPlaceTb.Text = "";
            NumPlaqueCb.SelectedIndex = -1;
            ClientCb.SelectedIndex = -1;
            IdTrajetTb.Text = "";
            DateDepartDtp.Value = DateTime.Today;
            HeureDepartDtp.Value = DateTime.Now;
        }


        private void ActualiserBtn_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void retourBtn_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            ResetForm();
        }


    }
}
