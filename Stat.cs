using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;




namespace LocationVoiture
{
    public partial class Stat : Form
    {

        Fonctions Con;
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);


        public Stat()
        {
            InitializeComponent();
            Con = new Fonctions();
            StyliserLabels();
            ChargerStats();
        }


        private void StyliserLabels()
        {
            // --- Label Total Réservations ---
            lblTotalReservations.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotalReservations.ForeColor = Color.White;
            lblTotalReservations.BackColor = Color.FromArgb(52, 152, 219); // Bleu moderne
            lblTotalReservations.TextAlign = ContentAlignment.MiddleCenter;
            lblTotalReservations.BorderStyle = BorderStyle.None;
            lblTotalReservations.AutoSize = false;
            lblTotalReservations.Width = 300;
            lblTotalReservations.Height = 60;
            lblTotalReservations.Padding = new Padding(10);
            lblTotalReservations.Cursor = Cursors.Hand;
            lblTotalReservations.FlatStyle = FlatStyle.Flat;
            lblTotalReservations.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, lblTotalReservations.Width, lblTotalReservations.Height, 15, 15));

            // --- Label Chiffre d’Affaires ---
            lblChiffreAffaire.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblChiffreAffaire.ForeColor = Color.White;
            lblChiffreAffaire.BackColor = Color.FromArgb(46, 204, 113); // Vert moderne
            lblChiffreAffaire.TextAlign = ContentAlignment.MiddleCenter;
            lblChiffreAffaire.BorderStyle = BorderStyle.None;
            lblChiffreAffaire.AutoSize = false;
            lblChiffreAffaire.Width = 300;
            lblChiffreAffaire.Height = 60;
            lblChiffreAffaire.Padding = new Padding(10);
            lblChiffreAffaire.Cursor = Cursors.Hand;
            lblChiffreAffaire.FlatStyle = FlatStyle.Flat;
            lblChiffreAffaire.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, lblChiffreAffaire.Width, lblChiffreAffaire.Height, 15, 15));

            // --- Petits effets de survol ---
            lblTotalReservations.MouseEnter += (s, e) => lblTotalReservations.BackColor = Color.FromArgb(41, 128, 185);
            lblTotalReservations.MouseLeave += (s, e) => lblTotalReservations.BackColor = Color.FromArgb(52, 152, 219);

            lblChiffreAffaire.MouseEnter += (s, e) => lblChiffreAffaire.BackColor = Color.FromArgb(39, 174, 96);
            lblChiffreAffaire.MouseLeave += (s, e) => lblChiffreAffaire.BackColor = Color.FromArgb(46, 204, 113);
        }



        private void ChargerStats()
        {
            try
            {
                // 🔹 1) Nombre total de réservations
                string reqTotal = "SELECT COUNT(*) FROM ReservationTbl";
                DataTable dtTotal = Con.RecupererData(reqTotal);
                int totalReservations = Convert.ToInt32(dtTotal.Rows[0][0]);
                lblTotalReservations.Text = "Total Réservations : " + totalReservations;

                // 🔹 2) Chiffre d’affaires global
                string reqCA = "SELECT SUM(prixTotal) FROM ReservationTbl";
                DataTable dtCA = Con.RecupererData(reqCA);
                decimal chiffreAffaire = dtCA.Rows[0][0] != DBNull.Value ? Convert.ToDecimal(dtCA.Rows[0][0]) : 0;
                lblChiffreAffaire.Text = "Chiffre d'Affaires : " + chiffreAffaire.ToString("N0") + " Ar";

                // 🔹 3) Réservations par trajet
                string reqParTrajet = @"
SELECT 
    t.idTrajet AS [ID Trajet],
    t.villeDepart + ' - ' + t.villeArrivee AS Trajet,
    v.NbPlace AS [Capacité Véhicule],
    COALESCE(SUM(r.nombrePlaces), 0) AS [Places Occupées],
    (v.NbPlace - COALESCE(SUM(r.nombrePlaces), 0)) AS [Places Disponibles],
    CAST(COUNT(r.idReservation) AS VARCHAR) + ' (' + 
        CAST(CAST(COUNT(r.idReservation) * 100.0 / NULLIF((SELECT COUNT(*) FROM ReservationTbl),0) AS DECIMAL(5,2)) AS VARCHAR) + '%)' AS [NbReservations (%)] ,
    t.prixPlace AS [Prix Unitaire (Ar)],
    COALESCE(SUM(r.prixTotal),0) AS [CA Trajet (Ar)]
FROM TrajetTbl t
INNER JOIN VoitureTbl v ON t.NumPlaque = v.NumPlaque
LEFT JOIN ReservationTbl r ON r.idTrajet = t.idTrajet
GROUP BY t.idTrajet, t.villeDepart, t.villeArrivee, v.NbPlace, t.prixPlace
ORDER BY t.idTrajet";

                DataTable dtParTrajet = Con.RecupererData(reqParTrajet);
                dgvParTrajet.DataSource = dtParTrajet;



                // 🔹 4) Remplir le Chart avec ID Trajet
                chartReservations.Series.Clear();
                chartReservations.ChartAreas.Clear();
                chartReservations.ChartAreas.Add("ChartArea1");

                var series = new System.Windows.Forms.DataVisualization.Charting.Series
                {
                    Name = "Réservations",
                    IsValueShownAsLabel = true,
                    ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column
                };

                chartReservations.Series.Add(series);

                foreach (DataRow row in dtParTrajet.Rows)
                {
                    string idTrajet = row["ID Trajet"].ToString();
                    int placesOccupees = Convert.ToInt32(row["Places Occupées"]);
                    series.Points.AddXY(idTrajet, placesOccupees);
                }

                chartReservations.Titles.Clear();
                chartReservations.Titles.Add("Réservations par ID Trajet");


            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des statistiques : " + ex.Message);
            }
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

        private void btnRetour_Click(object sender, EventArgs e)
        {
            Menu obj = new Menu();
            obj.Show();
            this.Hide();
        }

        private void chartReservations_Click(object sender, EventArgs e)
        {

        }

    }
}
