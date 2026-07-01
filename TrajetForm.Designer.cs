namespace LocationVoiture
{
    partial class TrajetForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TrajetForm));
            this.VilleDepartTb = new System.Windows.Forms.TextBox();
            this.VilleArriveeTb = new System.Windows.Forms.TextBox();
            this.PrixPlaceTb = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.DateDepartDtp = new System.Windows.Forms.DateTimePicker();
            this.HeureDepartDtp = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.NumPlaqueCb = new System.Windows.Forms.ComboBox();
            this.ClientCb = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.AjouterBtn = new System.Windows.Forms.Button();
            this.ModifierBtn = new System.Windows.Forms.Button();
            this.SupprimerBtn = new System.Windows.Forms.Button();
            this.AfficherBtn = new System.Windows.Forms.Button();
            this.TrajetDgv = new System.Windows.Forms.DataGridView();
            this.IdTrajetTb = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.ActualiserBtn = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label10 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.RetourLbl = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.TrajetDgv)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // VilleDepartTb
            // 
            this.VilleDepartTb.Location = new System.Drawing.Point(66, 182);
            this.VilleDepartTb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.VilleDepartTb.Name = "VilleDepartTb";
            this.VilleDepartTb.Size = new System.Drawing.Size(164, 26);
            this.VilleDepartTb.TabIndex = 0;
            // 
            // VilleArriveeTb
            // 
            this.VilleArriveeTb.Location = new System.Drawing.Point(278, 186);
            this.VilleArriveeTb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.VilleArriveeTb.Name = "VilleArriveeTb";
            this.VilleArriveeTb.Size = new System.Drawing.Size(164, 26);
            this.VilleArriveeTb.TabIndex = 1;
            // 
            // PrixPlaceTb
            // 
            this.PrixPlaceTb.Location = new System.Drawing.Point(521, 186);
            this.PrixPlaceTb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.PrixPlaceTb.Name = "PrixPlaceTb";
            this.PrixPlaceTb.Size = new System.Drawing.Size(164, 26);
            this.PrixPlaceTb.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(62, 156);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "Ville de Depart";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Crimson;
            this.label2.Location = new System.Drawing.Point(274, 156);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 22);
            this.label2.TabIndex = 4;
            this.label2.Text = "Ville d\'Arrivee";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Crimson;
            this.label3.Location = new System.Drawing.Point(517, 160);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(120, 22);
            this.label3.TabIndex = 5;
            this.label3.Text = "Prix d\'une Place";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // DateDepartDtp
            // 
            this.DateDepartDtp.Location = new System.Drawing.Point(753, 186);
            this.DateDepartDtp.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.DateDepartDtp.Name = "DateDepartDtp";
            this.DateDepartDtp.Size = new System.Drawing.Size(281, 26);
            this.DateDepartDtp.TabIndex = 6;
            // 
            // HeureDepartDtp
            // 
            this.HeureDepartDtp.CustomFormat = "Time";
            this.HeureDepartDtp.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.HeureDepartDtp.Location = new System.Drawing.Point(1116, 186);
            this.HeureDepartDtp.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.HeureDepartDtp.Name = "HeureDepartDtp";
            this.HeureDepartDtp.ShowUpDown = true;
            this.HeureDepartDtp.Size = new System.Drawing.Size(262, 26);
            this.HeureDepartDtp.TabIndex = 7;
            this.HeureDepartDtp.Value = new System.DateTime(2025, 10, 2, 15, 19, 0, 0);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(749, 160);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(112, 22);
            this.label4.TabIndex = 8;
            this.label4.Text = "Date de Depart";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Crimson;
            this.label5.Location = new System.Drawing.Point(1112, 160);
            this.label5.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(122, 22);
            this.label5.TabIndex = 9;
            this.label5.Text = "Heure de Depart";
            // 
            // NumPlaqueCb
            // 
            this.NumPlaqueCb.FormattingEnabled = true;
            this.NumPlaqueCb.Location = new System.Drawing.Point(636, 259);
            this.NumPlaqueCb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.NumPlaqueCb.Name = "NumPlaqueCb";
            this.NumPlaqueCb.Size = new System.Drawing.Size(199, 26);
            this.NumPlaqueCb.TabIndex = 10;
            // 
            // ClientCb
            // 
            this.ClientCb.FormattingEnabled = true;
            this.ClientCb.Location = new System.Drawing.Point(636, 338);
            this.ClientCb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ClientCb.Name = "ClientCb";
            this.ClientCb.Size = new System.Drawing.Size(199, 26);
            this.ClientCb.TabIndex = 11;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(632, 233);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 22);
            this.label6.TabIndex = 12;
            this.label6.Text = "Matricule (Voiture)";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Crimson;
            this.label7.Location = new System.Drawing.Point(632, 312);
            this.label7.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(79, 22);
            this.label7.TabIndex = 13;
            this.label7.Text = "Chauffeur";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // AjouterBtn
            // 
            this.AjouterBtn.BackColor = System.Drawing.Color.Teal;
            this.AjouterBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.AjouterBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Green;
            this.AjouterBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AjouterBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AjouterBtn.ForeColor = System.Drawing.Color.White;
            this.AjouterBtn.Location = new System.Drawing.Point(429, 384);
            this.AjouterBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.AjouterBtn.Name = "AjouterBtn";
            this.AjouterBtn.Size = new System.Drawing.Size(149, 33);
            this.AjouterBtn.TabIndex = 14;
            this.AjouterBtn.Text = "Ajouter";
            this.AjouterBtn.UseVisualStyleBackColor = false;
            this.AjouterBtn.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // ModifierBtn
            // 
            this.ModifierBtn.BackColor = System.Drawing.Color.Teal;
            this.ModifierBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.ModifierBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.ModifierBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ModifierBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ModifierBtn.ForeColor = System.Drawing.Color.White;
            this.ModifierBtn.Location = new System.Drawing.Point(648, 384);
            this.ModifierBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ModifierBtn.Name = "ModifierBtn";
            this.ModifierBtn.Size = new System.Drawing.Size(150, 33);
            this.ModifierBtn.TabIndex = 15;
            this.ModifierBtn.Text = "Modifier";
            this.ModifierBtn.UseVisualStyleBackColor = false;
            this.ModifierBtn.Click += new System.EventHandler(this.ModifierBtn_Click_1);
            // 
            // SupprimerBtn
            // 
            this.SupprimerBtn.BackColor = System.Drawing.Color.Teal;
            this.SupprimerBtn.FlatAppearance.BorderColor = System.Drawing.Color.Teal;
            this.SupprimerBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.SupprimerBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.SupprimerBtn.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SupprimerBtn.ForeColor = System.Drawing.Color.White;
            this.SupprimerBtn.Location = new System.Drawing.Point(862, 384);
            this.SupprimerBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.SupprimerBtn.Name = "SupprimerBtn";
            this.SupprimerBtn.Size = new System.Drawing.Size(150, 33);
            this.SupprimerBtn.TabIndex = 16;
            this.SupprimerBtn.Text = "Supprimer";
            this.SupprimerBtn.UseVisualStyleBackColor = false;
            this.SupprimerBtn.Click += new System.EventHandler(this.SupprimerBtn_Click_1);
            // 
            // AfficherBtn
            // 
            this.AfficherBtn.Location = new System.Drawing.Point(1660, 107);
            this.AfficherBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.AfficherBtn.Name = "AfficherBtn";
            this.AfficherBtn.Size = new System.Drawing.Size(125, 32);
            this.AfficherBtn.TabIndex = 17;
            this.AfficherBtn.Text = "Affficher";
            this.AfficherBtn.UseVisualStyleBackColor = true;
            this.AfficherBtn.Visible = false;
            this.AfficherBtn.Click += new System.EventHandler(this.AfficherBtn_Click_1);
            // 
            // TrajetDgv
            // 
            this.TrajetDgv.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.TrajetDgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.TrajetDgv.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.TrajetDgv.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TrajetDgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TrajetDgv.Location = new System.Drawing.Point(31, 480);
            this.TrajetDgv.Name = "TrajetDgv";
            this.TrajetDgv.Size = new System.Drawing.Size(1404, 328);
            this.TrajetDgv.TabIndex = 18;
            this.TrajetDgv.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.TrajetDgv_CellClick);
            // 
            // IdTrajetTb
            // 
            this.IdTrajetTb.Location = new System.Drawing.Point(1655, 54);
            this.IdTrajetTb.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.IdTrajetTb.Name = "IdTrajetTb";
            this.IdTrajetTb.Size = new System.Drawing.Size(164, 26);
            this.IdTrajetTb.TabIndex = 19;
            this.IdTrajetTb.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(1655, 28);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 18);
            this.label8.TabIndex = 20;
            this.label8.Text = "Id Trajet";
            this.label8.Visible = false;
            // 
            // ActualiserBtn
            // 
            this.ActualiserBtn.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.ActualiserBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ActualiserBtn.Location = new System.Drawing.Point(673, 870);
            this.ActualiserBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ActualiserBtn.Name = "ActualiserBtn";
            this.ActualiserBtn.Size = new System.Drawing.Size(125, 32);
            this.ActualiserBtn.TabIndex = 21;
            this.ActualiserBtn.Text = "Actualiser";
            this.ActualiserBtn.UseVisualStyleBackColor = true;
            this.ActualiserBtn.Click += new System.EventHandler(this.ActualiserBtn_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.label10);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1478, 39);
            this.panel1.TabIndex = 28;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Comic Sans MS", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(580, 7);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(274, 24);
            this.label10.TabIndex = 1;
            this.label10.Text = "Gestion du Coopérative Sonatra+";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(658, 43);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(118, 78);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 49;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1230, 862);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(43, 46);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 51;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // RetourLbl
            // 
            this.RetourLbl.AutoSize = true;
            this.RetourLbl.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RetourLbl.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RetourLbl.ForeColor = System.Drawing.Color.Crimson;
            this.RetourLbl.Location = new System.Drawing.Point(1279, 874);
            this.RetourLbl.Name = "RetourLbl";
            this.RetourLbl.Size = new System.Drawing.Size(156, 22);
            this.RetourLbl.TabIndex = 50;
            this.RetourLbl.Text = "Menu Principale";
            this.RetourLbl.Click += new System.EventHandler(this.RetourLbl_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 931);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1478, 24);
            this.panel2.TabIndex = 52;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Corbel", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(596, 5);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(295, 15);
            this.label9.TabIndex = 6;
            this.label9.Text = "Developper par Manou 110I24 DAII L2 - EMIT  @2025\r\n";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Dubai", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.White;
            this.label11.Location = new System.Drawing.Point(365, 2);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(13, 22);
            this.label11.TabIndex = 5;
            this.label11.Text = " ";
            // 
            // pictureBox2
            // 
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(715, 836);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 27);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 56;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.DarkRed;
            this.label12.Location = new System.Drawing.Point(626, 124);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(187, 22);
            this.label12.TabIndex = 57;
            this.label12.Text = "Gestion des Trajets";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.DarkRed;
            this.label13.Location = new System.Drawing.Point(644, 453);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(173, 22);
            this.label13.TabIndex = 58;
            this.label13.Text = "Liste des Voitures";
            // 
            // TrajetForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1478, 955);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.RetourLbl);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ActualiserBtn);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.IdTrajetTb);
            this.Controls.Add(this.TrajetDgv);
            this.Controls.Add(this.AfficherBtn);
            this.Controls.Add(this.SupprimerBtn);
            this.Controls.Add(this.ModifierBtn);
            this.Controls.Add(this.AjouterBtn);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ClientCb);
            this.Controls.Add(this.NumPlaqueCb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.HeureDepartDtp);
            this.Controls.Add(this.DateDepartDtp);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.PrixPlaceTb);
            this.Controls.Add(this.VilleArriveeTb);
            this.Controls.Add(this.VilleDepartTb);
            this.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "TrajetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TrajetForm";
            this.Load += new System.EventHandler(this.TrajetForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TrajetDgv)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox VilleDepartTb;
        private System.Windows.Forms.TextBox VilleArriveeTb;
        private System.Windows.Forms.TextBox PrixPlaceTb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker DateDepartDtp;
        private System.Windows.Forms.DateTimePicker HeureDepartDtp;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox NumPlaqueCb;
        private System.Windows.Forms.ComboBox ClientCb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button AjouterBtn;
        private System.Windows.Forms.Button ModifierBtn;
        private System.Windows.Forms.Button SupprimerBtn;
        private System.Windows.Forms.Button AfficherBtn;
        private System.Windows.Forms.DataGridView TrajetDgv;
        private System.Windows.Forms.TextBox IdTrajetTb;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button ActualiserBtn;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label RetourLbl;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
    }
}