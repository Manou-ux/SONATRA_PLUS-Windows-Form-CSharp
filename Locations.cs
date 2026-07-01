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
    public partial class Locations : Form
    {
        Fonctions Con;
        public Locations()
        {
            InitializeComponent();
            Con = new Fonctions();
            AfficherLocation();
        }
        private void AfficherLocation()
        {
            string Requete = "select * from LocationTbl";
            LocationListe.DataSource = Con.RecupererData(Requete);
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void RetourLbl_Click(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private void Locations_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'locationVoitureBDDataSet8.ClientTbl' table. You can move, or remove it, as needed.

        }

        private void EnregistrerBtn_Click(object sender, EventArgs e)
        {

        }

        private void LocationListe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Locations));
            this.RetourLbl = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LocationListe = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.SupprimerBtn = new System.Windows.Forms.Button();
            this.EnregistrerBtn = new System.Windows.Forms.Button();
            this.ModifierBtn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.CoutLb = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.VoitureCb = new System.Windows.Forms.ComboBox();
            this.voitureTblBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.locationVoitureBDDataSet = new LocationVoiture.LocationVoitureBDDataSet();
            this.ClientCb = new System.Windows.Forms.ComboBox();
            this.clientTblBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.locationVoitureBDDataSet2 = new LocationVoiture.LocationVoitureBDDataSet2();
            this.LocationDt = new System.Windows.Forms.DateTimePicker();
            this.RetourDt = new System.Windows.Forms.DateTimePicker();
            this.voitureTblTableAdapter = new LocationVoiture.LocationVoitureBDDataSetTableAdapters.VoitureTblTableAdapter();
            this.locationVoitureBDDataSet1 = new LocationVoiture.LocationVoitureBDDataSet1();
            this.clientTblBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.clientTblTableAdapter = new LocationVoiture.LocationVoitureBDDataSet1TableAdapters.ClientTblTableAdapter();
            this.clientTblTableAdapter1 = new LocationVoiture.LocationVoitureBDDataSet2TableAdapters.ClientTblTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LocationListe)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.voitureTblBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientTblBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientTblBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // RetourLbl
            // 
            this.RetourLbl.AutoSize = true;
            this.RetourLbl.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RetourLbl.ForeColor = System.Drawing.Color.Crimson;
            this.RetourLbl.Location = new System.Drawing.Point(1310, 892);
            this.RetourLbl.Name = "RetourLbl";
            this.RetourLbl.Size = new System.Drawing.Size(156, 22);
            this.RetourLbl.TabIndex = 69;
            this.RetourLbl.Text = "Menu Principale";
            this.RetourLbl.Click += new System.EventHandler(this.RetourLbl_Click_1);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(667, 56);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(93, 69);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 68;
            this.pictureBox3.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(546, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(366, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Application Gestion de Location Automobiles";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(596, 5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(249, 15);
            this.label9.TabIndex = 6;
            this.label9.Text = "Developper par Manou 110I24 DAII L2 - EMIT";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Dubai", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(365, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(13, 22);
            this.label3.TabIndex = 5;
            this.label3.Text = " ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1261, 880);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(43, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 70;
            this.pictureBox1.TabStop = false;
            // 
            // LocationListe
            // 
            this.LocationListe.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.LocationListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.LocationListe.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.LocationListe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LocationListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.LocationListe.Location = new System.Drawing.Point(31, 480);
            this.LocationListe.Name = "LocationListe";
            this.LocationListe.Size = new System.Drawing.Size(1404, 328);
            this.LocationListe.TabIndex = 66;
            this.LocationListe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.LocationListe_CellClick);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkRed;
            this.label10.Location = new System.Drawing.Point(634, 421);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(185, 22);
            this.label10.TabIndex = 65;
            this.label10.Text = "Liste des Locations";
            // 
            // SupprimerBtn
            // 
            this.SupprimerBtn.BackColor = System.Drawing.Color.Teal;
            this.SupprimerBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.SupprimerBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Maroon;
            this.SupprimerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SupprimerBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SupprimerBtn.ForeColor = System.Drawing.Color.White;
            this.SupprimerBtn.Location = new System.Drawing.Point(868, 272);
            this.SupprimerBtn.Name = "SupprimerBtn";
            this.SupprimerBtn.Size = new System.Drawing.Size(149, 33);
            this.SupprimerBtn.TabIndex = 64;
            this.SupprimerBtn.Text = "Supprimer";
            this.SupprimerBtn.UseVisualStyleBackColor = false;
            this.SupprimerBtn.Click += new System.EventHandler(this.SupprimerBtn_Click);
            // 
            // EnregistrerBtn
            // 
            this.EnregistrerBtn.BackColor = System.Drawing.Color.Teal;
            this.EnregistrerBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.EnregistrerBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Green;
            this.EnregistrerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.EnregistrerBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnregistrerBtn.ForeColor = System.Drawing.Color.White;
            this.EnregistrerBtn.Location = new System.Drawing.Point(638, 272);
            this.EnregistrerBtn.Name = "EnregistrerBtn";
            this.EnregistrerBtn.Size = new System.Drawing.Size(149, 33);
            this.EnregistrerBtn.TabIndex = 63;
            this.EnregistrerBtn.Text = "Enregistrer";
            this.EnregistrerBtn.UseVisualStyleBackColor = false;
            this.EnregistrerBtn.Click += new System.EventHandler(this.EnregistrerBtn_Click_1);
            // 
            // ModifierBtn
            // 
            this.ModifierBtn.BackColor = System.Drawing.Color.Teal;
            this.ModifierBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.ModifierBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Navy;
            this.ModifierBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ModifierBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ModifierBtn.ForeColor = System.Drawing.Color.White;
            this.ModifierBtn.Location = new System.Drawing.Point(423, 272);
            this.ModifierBtn.Name = "ModifierBtn";
            this.ModifierBtn.Size = new System.Drawing.Size(149, 33);
            this.ModifierBtn.TabIndex = 62;
            this.ModifierBtn.Text = "Modifier";
            this.ModifierBtn.UseVisualStyleBackColor = false;
            this.ModifierBtn.Click += new System.EventHandler(this.ModifierBtn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Crimson;
            this.label8.Location = new System.Drawing.Point(1071, 179);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(43, 22);
            this.label8.TabIndex = 61;
            this.label8.Text = "Coût";
            // 
            // CoutLb
            // 
            this.CoutLb.Location = new System.Drawing.Point(1075, 204);
            this.CoutLb.Name = "CoutLb";
            this.CoutLb.Size = new System.Drawing.Size(163, 26);
            this.CoutLb.TabIndex = 60;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(560, 179);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(127, 22);
            this.label6.TabIndex = 59;
            this.label6.Text = "Date de Location";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Crimson;
            this.label5.Location = new System.Drawing.Point(275, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 22);
            this.label5.TabIndex = 57;
            this.label5.Text = "Client";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(27, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 22);
            this.label4.TabIndex = 56;
            this.label4.Text = "Voiture";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 931);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1478, 24);
            this.panel2.TabIndex = 54;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(634, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(211, 22);
            this.label2.TabIndex = 53;
            this.label2.Text = "Gestion des Locations";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1478, 39);
            this.panel1.TabIndex = 52;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Crimson;
            this.label7.Location = new System.Drawing.Point(830, 179);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(113, 22);
            this.label7.TabIndex = 71;
            this.label7.Text = "Date de Retour";
            // 
            // VoitureCb
            // 
            this.VoitureCb.DataSource = this.voitureTblBindingSource;
            this.VoitureCb.DisplayMember = "Modele";
            this.VoitureCb.FormattingEnabled = true;
            this.VoitureCb.Location = new System.Drawing.Point(31, 204);
            this.VoitureCb.Name = "VoitureCb";
            this.VoitureCb.Size = new System.Drawing.Size(162, 26);
            this.VoitureCb.TabIndex = 72;
            this.VoitureCb.ValueMember = "Modele";
            // 
            // voitureTblBindingSource
            // 
            this.voitureTblBindingSource.DataMember = "VoitureTbl";
            this.voitureTblBindingSource.DataSource = this.locationVoitureBDDataSet;
            // 
            // locationVoitureBDDataSet
            // 
            this.locationVoitureBDDataSet.DataSetName = "LocationVoitureBDDataSet";
            this.locationVoitureBDDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ClientCb
            // 
            this.ClientCb.DataSource = this.clientTblBindingSource1;
            this.ClientCb.DisplayMember = "ClId";
            this.ClientCb.FormattingEnabled = true;
            this.ClientCb.Location = new System.Drawing.Point(279, 204);
            this.ClientCb.Name = "ClientCb";
            this.ClientCb.Size = new System.Drawing.Size(162, 26);
            this.ClientCb.TabIndex = 73;
            this.ClientCb.ValueMember = "ClId";
            // 
            // clientTblBindingSource1
            // 
            this.clientTblBindingSource1.DataMember = "ClientTbl";
            this.clientTblBindingSource1.DataSource = this.locationVoitureBDDataSet2;
            // 
            // locationVoitureBDDataSet2
            // 
            this.locationVoitureBDDataSet2.DataSetName = "LocationVoitureBDDataSet2";
            this.locationVoitureBDDataSet2.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // LocationDt
            // 
            this.LocationDt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.LocationDt.Location = new System.Drawing.Point(564, 204);
            this.LocationDt.Name = "LocationDt";
            this.LocationDt.Size = new System.Drawing.Size(200, 26);
            this.LocationDt.TabIndex = 74;
            // 
            // RetourDt
            // 
            this.RetourDt.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.RetourDt.Location = new System.Drawing.Point(834, 204);
            this.RetourDt.Name = "RetourDt";
            this.RetourDt.Size = new System.Drawing.Size(200, 26);
            this.RetourDt.TabIndex = 75;
            // 
            // voitureTblTableAdapter
            // 
            this.voitureTblTableAdapter.ClearBeforeFill = true;
            // 
            // locationVoitureBDDataSet1
            // 
            this.locationVoitureBDDataSet1.DataSetName = "LocationVoitureBDDataSet1";
            this.locationVoitureBDDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // clientTblBindingSource
            // 
            this.clientTblBindingSource.DataMember = "ClientTbl";
            this.clientTblBindingSource.DataSource = this.locationVoitureBDDataSet1;
            // 
            // clientTblTableAdapter
            // 
            this.clientTblTableAdapter.ClearBeforeFill = true;
            // 
            // clientTblTableAdapter1
            // 
            this.clientTblTableAdapter1.ClearBeforeFill = true;
            // 
            // Locations
            // 
            this.ClientSize = new System.Drawing.Size(1478, 955);
            this.Controls.Add(this.RetourDt);
            this.Controls.Add(this.LocationDt);
            this.Controls.Add(this.ClientCb);
            this.Controls.Add(this.VoitureCb);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.RetourLbl);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.LocationListe);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.SupprimerBtn);
            this.Controls.Add(this.EnregistrerBtn);
            this.Controls.Add(this.ModifierBtn);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.CoutLb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Locations";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Locations_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LocationListe)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.voitureTblBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientTblBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.locationVoitureBDDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clientTblBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Label RetourLbl;
        private PictureBox pictureBox3;
        private Label label1;
        private Label label9;
        private Label label3;
        private PictureBox pictureBox1;
        private DataGridView LocationListe;
        private Label label10;
        private Button SupprimerBtn;
        private Button EnregistrerBtn;
        private Button ModifierBtn;
        private Label label8;
        private TextBox CoutLb;
        private Label label6;
        private Label label5;
        private Label label4;
        private Panel panel2;
        private Label label2;
        private Panel panel1;
        private Label label7;
        private ComboBox VoitureCb;
        private ComboBox ClientCb;
        private DateTimePicker LocationDt;
        private DateTimePicker RetourDt;

        private void EnregistrerBtn_Click_1(object sender, EventArgs e)
        {
            if (VoitureCb.SelectedIndex == -1 || ClientCb.SelectedIndex == -1 || CoutLb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Voiture = VoitureCb.SelectedValue.ToString();
                    string Client = ClientCb.SelectedValue.ToString();
                    string DateLocation = LocationDt.Value.ToString();
                    string DateRetour = RetourDt.Value.ToString();
                    int Cout = Convert.ToInt32(CoutLb.Text);

                    string Req = "insert into LocationTbl values('{0}','{1}','{2}','{3}',{4})";
                    Req = string.Format(Req, Voiture, Client, DateLocation, DateRetour, Cout);
                    Con.EnvoyerData(Req);
                    AfficherLocation();
                    MessageBox.Show("Location Enregistrer ! ");
                    VoitureCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    CoutLb.Text = "";
                }
                catch (Exception Ex)
                {

                    MessageBox.Show(Ex.Message);
                }
            }
        }
        string Cle = "";
        private void LocationListe_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RetourLbl_Click_1(object sender, EventArgs e)
        {
            Menu Obj = new Menu();
            Obj.Show();
            this.Hide();
        }

        private LocationVoitureBDDataSet locationVoitureBDDataSet;
        private BindingSource voitureTblBindingSource;
        private IContainer components;
        private LocationVoitureBDDataSetTableAdapters.VoitureTblTableAdapter voitureTblTableAdapter;

        private void Locations_Load_1(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'locationVoitureBDDataSet2.ClientTbl' table. You can move, or remove it, as needed.
            this.clientTblTableAdapter1.Fill(this.locationVoitureBDDataSet2.ClientTbl);
            // TODO: This line of code loads data into the 'locationVoitureBDDataSet1.ClientTbl' table. You can move, or remove it, as needed.
            this.clientTblTableAdapter.Fill(this.locationVoitureBDDataSet1.ClientTbl);
            // TODO: This line of code loads data into the 'locationVoitureBDDataSet.VoitureTbl' table. You can move, or remove it, as needed.
            this.voitureTblTableAdapter.Fill(this.locationVoitureBDDataSet.VoitureTbl);

        }

        private LocationVoitureBDDataSet1 locationVoitureBDDataSet1;
        private BindingSource clientTblBindingSource;
        private LocationVoitureBDDataSet1TableAdapters.ClientTblTableAdapter clientTblTableAdapter;
        private LocationVoitureBDDataSet2 locationVoitureBDDataSet2;
        private BindingSource clientTblBindingSource1;
        private LocationVoitureBDDataSet2TableAdapters.ClientTblTableAdapter clientTblTableAdapter1;

        private void ModifierBtn_Click(object sender, EventArgs e)
        {
            if (VoitureCb.SelectedIndex == -1 || ClientCb.SelectedIndex == -1 || CoutLb.Text == "")
            {
                MessageBox.Show("Information Incomplete ! ");
            }
            else
            {
                try
                {
                    string Voiture = VoitureCb.SelectedValue.ToString();
                    string Client = ClientCb.SelectedValue.ToString();
                    string DateLocation = LocationDt.Value.ToString();
                    string DateRetour = RetourDt.Value.ToString();
                    int Cout = Convert.ToInt32(CoutLb.Text);

                    string Req = "update LocationTbl set Voiture = '{0}',Client = '{1}',DateLocaton = '{2}',DateRetour = '{3}',Cout = {4} where LocId = {5} ";
                    Req = string.Format(Req, Voiture, Client, DateLocation, DateRetour, Cout, Cle);
                    Con.EnvoyerData(Req);
                    AfficherLocation();
                    MessageBox.Show("Location Modifier ! ");
                    VoitureCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    CoutLb.Text = "";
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
                    string Req = "delete from LocationTbl where LocId ='{0}'";
                    Req = string.Format(Req, Cle);
                    Con.EnvoyerData(Req);
                    AfficherLocation();
                    MessageBox.Show("Location Supprimer ! ");
                    VoitureCb.SelectedIndex = -1;
                    ClientCb.SelectedIndex = -1;
                    CoutLb.Text = "";
                }
                catch (Exception Ex)
                {

                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void LocationListe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < LocationListe.Rows.Count)
            {
                DataGridViewRow row = LocationListe.Rows[e.RowIndex];

                if (row.Cells[0].Value != null && row.Cells[1].Value != null &&
                    row.Cells[2].Value != null && row.Cells[3].Value != null &&
                    row.Cells[4].Value != null && row.Cells[5].Value != null)
                {
                    VoitureCb.Text = row.Cells[1].Value.ToString();
                    ClientCb.Text = row.Cells[2].Value.ToString();
                    LocationDt.Text = row.Cells[3].Value.ToString();
                    RetourDt.Text = row.Cells[4].Value.ToString();
                    CoutLb.Text = row.Cells[5].Value.ToString();
                    Cle = row.Cells[0].Value.ToString(); // Id location
                }
                else
                {
                    Cle = "";
                }
            }
        }

    }
}
