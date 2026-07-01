using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Printing;


namespace LocationVoiture
{
    public partial class ReservationForm : Form
    {
        Fonctions Con;


        // ✅ Déclaration des variables globales pour l'impression
        private PrintDocument printDocument = new PrintDocument();
        private string infosReservation = "";

        public ReservationForm()
        {
            InitializeComponent();
            Con = new Fonctions();
            LoadTrajets();
            AfficherReservations();

            // Remplit le ComboBox
            CbSexe.Items.Clear();
            CbSexe.Items.Add("Masculin");
            CbSexe.Items.Add("Feminin");
            CbSexe.Items.Add("Autre");
            CbSexe.DropDownStyle = ComboBoxStyle.DropDownList;
            CbSexe.SelectedIndex = -1;

            // PrixTotal non saisissable
            PrixTotalTb.ReadOnly = true;



            // 👉 Abonnement à l'événement PrintPage
            printDocument.PrintPage += new PrintPageEventHandler(printDocument_PrintPage);


        }

        // Charger les trajets dans le ComboBox
        private void LoadTrajets()
        {
            try
            {
                string Req = "SELECT idTrajet, villeDepart + ' - ' + villeArrivee AS Trajet, prixPlace FROM TrajetTbl";
                DataTable dt = Con.RecupererData(Req);
                TrajetCb.DataSource = dt;
                TrajetCb.DisplayMember = "Trajet";
                TrajetCb.ValueMember = "idTrajet";
                TrajetCb.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Afficher les réservations
        private void AfficherReservations()
        {
            try
            {
                string Req = "SELECT * FROM ReservationTbl";
                ReservationDgv.DataSource = Con.RecupererData(Req);


                // Réorganiser les colonnes : placer Sexe après Age
                ReservationDgv.Columns["SexeLibelle"].DisplayIndex =
                    ReservationDgv.Columns["Age"].DisplayIndex + 1;

                // Renommer les colonnes pour l'affichage
                if (ReservationDgv.Columns["prixTotal"] != null)
                    ReservationDgv.Columns["prixTotal"].HeaderText = "Prix Total (Ar)";

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Calcul du prix total
        private void CalculerPrixTotal()
        {
            if (TrajetCb.SelectedIndex != -1 && NbPlacesTb.Text != "")
            {
                try
                {
                    string Req = "SELECT prixPlace FROM TrajetTbl WHERE idTrajet=" + TrajetCb.SelectedValue;
                    DataTable dt = Con.RecupererData(Req);
                    int prixPlace = Convert.ToInt32(dt.Rows[0][0]);
                    int nbPlaces = int.Parse(NbPlacesTb.Text);

                    PrixTotalTb.Text = (prixPlace * nbPlaces).ToString();
                }
                catch { }
            }
        }

        private void AjouterBtn_Click(object sender, EventArgs e)
        {
            if (NomTb.Text == "" || AgeTb.Text == "" || CbSexe.SelectedIndex == -1 || TelTb.Text == "" ||
               CINTb.Text == "" || NbPlacesTb.Text == "" || TrajetCb.SelectedIndex == -1)
            {
                MessageBox.Show("Informations manquantes !");
            }
            else
            {
                try
                {
                    CalculerPrixTotal();
                    string nom = NomTb.Text;
                    string age = AgeTb.Text;
                    string tel = TelTb.Text;
                    string cin = CINTb.Text;
                    string idTrajet = TrajetCb.SelectedValue.ToString();
                    string nbPlaces = NbPlacesTb.Text;
                    string prixTotal = PrixTotalTb.Text;
                    string sexeLibelle = CbSexe.SelectedItem.ToString();

                    string Req = "INSERT INTO ReservationTbl (Nom, Age, SexeLibelle, Tel, CIN, idTrajet, nombrePlaces, prixTotal) " +
                                 "VALUES('{0}', {1}, '{2}', '{3}', '{4}', '{5}', {6}, {7})";
                    Req = string.Format(Req, nom, age, sexeLibelle, tel, cin, idTrajet, nbPlaces, prixTotal);

                    Con.EnvoyerData(Req);

                    AfficherReservations();
                    MessageBox.Show("Réservation enregistrée !");

                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (IdReservationTb.Text == "")
            {
                MessageBox.Show("Sélectionnez une réservation !");
            }
            else
            {
                try
                {
                    CalculerPrixTotal();
                    string idReservation = IdReservationTb.Text;
                    string nom = NomTb.Text;
                    string age = AgeTb.Text;
                    string tel = TelTb.Text;
                    string cin = CINTb.Text;
                    string idTrajet = TrajetCb.SelectedValue.ToString();
                    string nbPlaces = NbPlacesTb.Text;
                    string prixTotal = PrixTotalTb.Text;
                    string sexeLibelle = CbSexe.SelectedItem.ToString();

                    string Req = "UPDATE ReservationTbl SET Nom='{0}', Age={1}, SexeLibelle='{2}', Tel='{3}', CIN='{4}', " +
                                 "idTrajet={5}, nombrePlaces={6}, prixTotal={7} WHERE idReservation={8}";
                    Req = string.Format(Req, nom, age, sexeLibelle, tel, cin, idTrajet, nbPlaces, prixTotal, idReservation);

                    Con.EnvoyerData(Req);
                    AfficherReservations();
                    MessageBox.Show("Réservation modifiée !");

                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void SupprimerBtn_Click(object sender, EventArgs e)
        {
            if (IdReservationTb.Text == "")
            {
                MessageBox.Show("Sélectionnez une réservation !");
            }
            else
            {
                try
                {
                    string Req = "DELETE FROM ReservationTbl WHERE idReservation=" + IdReservationTb.Text;
                    Con.EnvoyerData(Req);
                    AfficherReservations();
                    MessageBox.Show("Réservation supprimée !");
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        // Sélection dans le DataGridView
        private void ReservationDgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {

                // ✅ Sélectionne explicitement la ligne cliquée
                ReservationDgv.Rows[e.RowIndex].Selected = true;

                DataGridViewRow row = ReservationDgv.Rows[e.RowIndex];
                IdReservationTb.Text = row.Cells["idReservation"].Value.ToString();
                NomTb.Text = row.Cells["Nom"].Value.ToString();
                AgeTb.Text = row.Cells["Age"].Value.ToString();
                string sexeLibelleValeur = row.Cells["SexeLibelle"].Value.ToString();
                CbSexe.SelectedItem = sexeLibelleValeur;
                TelTb.Text = row.Cells["Tel"].Value.ToString();
                CINTb.Text = row.Cells["CIN"].Value.ToString();
                TrajetCb.SelectedValue = row.Cells["idTrajet"].Value;
                NbPlacesTb.Text = row.Cells["nombrePlaces"].Value.ToString();
                PrixTotalTb.Text = row.Cells["prixTotal"].Value.ToString();

            }
        }

        // Reset du formulaire
        private void ResetForm()
        {
            IdReservationTb.Text = "";
            NomTb.Text = "";
            AgeTb.Text = "";
            TelTb.Text = "";
            CINTb.Text = "";
            TrajetCb.SelectedIndex = -1;
            NbPlacesTb.Text = "";
            PrixTotalTb.Text = "";
            CbSexe.SelectedIndex = -1;
        }

        // Quand on change le trajet ou nbPlaces → recalcul
        private void TrajetCb_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculerPrixTotal();
        }

        private void NbPlacesTb_TextChanged(object sender, EventArgs e)
        {
            CalculerPrixTotal();
        }

        private void ResetBtn_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void retourBtn_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void TrajetCb_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // --- MARGES ET PARAMÈTRES ---
            int leftMargin = 80;
            int topMargin = 80;
            int lineHeight = 30;
            int yPos = topMargin;

            // --- POLICES ET PINCEAUX ---
            Font titreFont = new Font("Arial", 20, FontStyle.Bold);
            Font headerFont = new Font("Arial", 14, FontStyle.Bold);
            Font labelFont = new Font("Arial", 12, FontStyle.Bold);      // Pour les titres : Nom, CIN, etc.
            Font valueFont = new Font("Arial", 12, FontStyle.Italic);    // Pour les valeurs : Rabe, 25, etc.
            Brush labelBrush = Brushes.Black;
            Brush valueBrush = Brushes.DimGray;

            // --- AFFICHER LE LOGO ---
            try
            {
                // ⚙️ Chemin vers ton image (mets le chemin complet ou copie l’image dans le dossier bin\Debug)
                string logoPath = @"C:\Users\Manou\Pictures\icon voiture\maxrddesdefault.jpg";
                Image logo = Image.FromFile(logoPath);
                e.Graphics.DrawImage(logo, leftMargin, yPos, 80, 80);
            }
            catch
            {
                // Ignore si pas trouvé
                e.Graphics.DrawString("🚗", new Font("Arial", 28), Brushes.Gray, leftMargin, yPos + 10);
            }

            // --- TITRE PRINCIPAL ---
            e.Graphics.DrawString("Facture de Réservation SONATRA+", titreFont, labelBrush, leftMargin + 120, yPos + 20);
            yPos += 100;

            // --- LIGNE DE SÉPARATION ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.PageBounds.Width - leftMargin, yPos);
            yPos += 40;

            // --- SOUS-TITRE ---
            e.Graphics.DrawString("📄 Détails de la réservation", headerFont, labelBrush, leftMargin, yPos);
            yPos += 50;

            // --- DÉCOUPAGE DES INFOS ---
            string[] lignes = infosReservation.Split('\n');
            foreach (string ligne in lignes)
            {
                if (!string.IsNullOrWhiteSpace(ligne))
                {
                    string texte = ligne.Trim();
                    string label = texte;
                    string valeur = "";

                    // Séparer titre et valeur
                    int idx = texte.IndexOf(':');
                    if (idx != -1 && idx < texte.Length - 1)
                    {
                        label = texte.Substring(0, idx + 1);
                        valeur = texte.Substring(idx + 1).Trim();
                    }

                    // Ajout d’icônes selon le mot-clé
                    if (label.StartsWith("Nom")) label = " " + label;
                    else if (label.StartsWith("Âge")) label = " " + label;
                    else if (label.StartsWith("Sexe")) label = " " + label;
                    else if (label.StartsWith("Tel")) label = " " + label;
                    else if (label.StartsWith("CIN")) label = " " + label;
                    else if (label.StartsWith("Trajet")) label = " " + label;
                    else if (label.StartsWith("Nb Places")) label = " " + label;
                    else if (label.StartsWith("Prix Total")) label = " " + label;

                    // Affichage : label + valeur différenciés
                    e.Graphics.DrawString(label, labelFont, labelBrush, leftMargin + 20, yPos);
                    e.Graphics.DrawString(" " + valeur, valueFont, valueBrush, leftMargin + 180, yPos);
                    yPos += lineHeight;
                }
            }

            yPos += 20;

            // --- LIGNE DE SÉPARATION ---
            e.Graphics.DrawLine(Pens.Black, leftMargin, yPos, e.PageBounds.Width - leftMargin, yPos);
            yPos += 40;

            // --- PIED DE PAGE ---
            e.Graphics.DrawString("Fait le : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), valueFont, labelBrush, leftMargin, yPos);
            e.Graphics.DrawString("Signature de l'agence :", labelFont, labelBrush, e.PageBounds.Width - 300, yPos);
            yPos += 50;

            e.Graphics.DrawRectangle(Pens.Gray, e.PageBounds.Width - 310, yPos, 200, 50); // cadre pour signature

            // --- CADRE EXTÉRIEUR ---
            e.Graphics.DrawRectangle(Pens.LightGray, leftMargin - 40, topMargin - 40,
                e.PageBounds.Width - 2 * (leftMargin - 40), yPos - topMargin + 100);
        }




        private void label15_Click(object sender, EventArgs e)
        {
            if (ReservationDgv.CurrentRow != null)
            {
                DataGridViewRow row = ReservationDgv.CurrentRow;

                // 🔍 Récupérer le trajet lisible
                string trajet = "";
                try
                {
                    string idTrajet = row.Cells["idTrajet"].Value.ToString();
                    string reqTrajet = "SELECT villeDepart + ' - ' + villeArrivee FROM TrajetTbl WHERE idTrajet=" + idTrajet;
                    DataTable dt = Con.RecupererData(reqTrajet);
                    if (dt.Rows.Count > 0)
                        trajet = dt.Rows[0][0].ToString();
                }
                catch { trajet = "(Trajet inconnu)"; }

                infosReservation =
                    
                    "ID: " + row.Cells["idReservation"].Value.ToString() + "\n" +
                    "Nom: " + row.Cells["Nom"].Value.ToString() + "\n" +
                    "Âge: " + row.Cells["Age"].Value.ToString() + "\n" +
                    "Sexe: " + row.Cells["SexeLibelle"].Value.ToString() + "\n" +
                    "Tel: " + row.Cells["Tel"].Value.ToString() + "\n" +
                    "CIN: " + row.Cells["CIN"].Value.ToString() + "\n" +
                    "Trajet: " + trajet + "\n" +
                    "Nb Places: " + row.Cells["nombrePlaces"].Value.ToString() + "\n" +
                    "Prix Total: " + row.Cells["prixTotal"].Value.ToString() + " Ar";

                PrintPreviewDialog preview = new PrintPreviewDialog();
                preview.Document = printDocument;
                preview.ShowDialog();
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une réservation à imprimer.");
            }
        }

        private void SearchBtn_Click(object sender, EventArgs e)
        {
            string searchValue = SearchTb.Text.Trim();

            if (string.IsNullOrEmpty(searchValue))
            {
                MessageBox.Show("Veuillez entrer un ID, un nom ou un CIN à rechercher !");
                return;
            }

            string requete;

            // Vérifier si l'utilisateur a saisi un nombre → recherche par ID
            int reservationId;
            if (int.TryParse(searchValue, out reservationId))
            {
                requete = string.Format("SELECT * FROM ReservationTbl WHERE idReservation = {0}", reservationId);
            }
            else
            {
                // Recherche partielle par nom ou CIN
                requete = string.Format(
                    "SELECT * FROM ReservationTbl WHERE Nom LIKE '%{0}%' OR CIN LIKE '%{0}%'",
                    searchValue
                );
            }

            try
            {
                DataTable result = Con.RecupererData(requete);
                if (result.Rows.Count > 0)
                {
                    ReservationDgv.DataSource = result;
                }
                else
                {
                    MessageBox.Show("Aucune réservation trouvée !");
                    ReservationDgv.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void ResetSearchBtn_Click(object sender, EventArgs e)
        {
            SearchTb.Text = "";       // Vide le TextBox de recherche
            AfficherReservations();   // Recharge toutes les réservations
        }





    }
}
