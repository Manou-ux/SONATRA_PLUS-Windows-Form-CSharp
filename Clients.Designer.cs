namespace LocationVoiture
{
    partial class Clients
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Clients));
            this.ClientListe = new System.Windows.Forms.DataGridView();
            this.label10 = new System.Windows.Forms.Label();
            this.SupprimerBtn = new System.Windows.Forms.Button();
            this.EnregistrerBtn = new System.Windows.Forms.Button();
            this.ModifierBtn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.NumPCliTb = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.TelCliTb = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.NomCliTb = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.AdrCliTb = new System.Windows.Forms.TextBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.RetourLbl = new System.Windows.Forms.Label();
            this.ResetBtn = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.SearchTb = new System.Windows.Forms.TextBox();
            this.SearchBtn = new System.Windows.Forms.Button();
            this.ResetSearchBtn = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.ClientListe)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // ClientListe
            // 
            this.ClientListe.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.ClientListe.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ClientListe.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.ClientListe.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ClientListe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ClientListe.Location = new System.Drawing.Point(31, 480);
            this.ClientListe.Name = "ClientListe";
            this.ClientListe.Size = new System.Drawing.Size(1404, 328);
            this.ClientListe.TabIndex = 43;
            this.ClientListe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClientListe_CellClick);
            this.ClientListe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ClientListe_CellContentClick);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.DarkRed;
            this.label10.Location = new System.Drawing.Point(634, 392);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(196, 22);
            this.label10.TabIndex = 42;
            this.label10.Text = "Liste des Chauffeurs";
            this.label10.Click += new System.EventHandler(this.label10_Click);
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
            this.SupprimerBtn.TabIndex = 41;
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
            this.EnregistrerBtn.TabIndex = 40;
            this.EnregistrerBtn.Text = "Enregistrer";
            this.EnregistrerBtn.UseVisualStyleBackColor = false;
            this.EnregistrerBtn.Click += new System.EventHandler(this.EnregistrerBtn_Click);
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
            this.ModifierBtn.TabIndex = 39;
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
            this.label8.Size = new System.Drawing.Size(136, 22);
            this.label8.TabIndex = 38;
            this.label8.Text = "Numero de Permis";
            // 
            // NumPCliTb
            // 
            this.NumPCliTb.Location = new System.Drawing.Point(1090, 204);
            this.NumPCliTb.Name = "NumPCliTb";
            this.NumPCliTb.Size = new System.Drawing.Size(281, 26);
            this.NumPCliTb.TabIndex = 37;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Crimson;
            this.label6.Location = new System.Drawing.Point(727, 179);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(162, 22);
            this.label6.TabIndex = 34;
            this.label6.Text = "Numero de Telephone";
            // 
            // TelCliTb
            // 
            this.TelCliTb.Location = new System.Drawing.Point(731, 204);
            this.TelCliTb.Name = "TelCliTb";
            this.TelCliTb.Size = new System.Drawing.Size(241, 26);
            this.TelCliTb.TabIndex = 33;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Crimson;
            this.label5.Location = new System.Drawing.Point(359, 179);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 22);
            this.label5.TabIndex = 31;
            this.label5.Text = "Adresse";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Crimson;
            this.label4.Location = new System.Drawing.Point(27, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 22);
            this.label4.TabIndex = 30;
            this.label4.Text = "Nom du Client";
            // 
            // NomCliTb
            // 
            this.NomCliTb.Location = new System.Drawing.Point(31, 204);
            this.NomCliTb.Name = "NomCliTb";
            this.NomCliTb.Size = new System.Drawing.Size(211, 26);
            this.NomCliTb.TabIndex = 29;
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Teal;
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 931);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1478, 24);
            this.panel2.TabIndex = 28;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkRed;
            this.label2.Location = new System.Drawing.Point(609, 128);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(222, 22);
            this.label2.TabIndex = 27;
            this.label2.Text = "Gestion des Chauffeurs";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 12.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(582, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(274, 24);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gestion du Coopérative Sonatra+";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Teal;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1478, 39);
            this.panel1.TabIndex = 26;
            // 
            // AdrCliTb
            // 
            this.AdrCliTb.Location = new System.Drawing.Point(363, 204);
            this.AdrCliTb.Name = "AdrCliTb";
            this.AdrCliTb.Size = new System.Drawing.Size(241, 26);
            this.AdrCliTb.TabIndex = 46;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(667, 56);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(93, 69);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 47;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(1230, 872);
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
            this.RetourLbl.Location = new System.Drawing.Point(1279, 884);
            this.RetourLbl.Name = "RetourLbl";
            this.RetourLbl.Size = new System.Drawing.Size(156, 22);
            this.RetourLbl.TabIndex = 50;
            this.RetourLbl.Text = "Menu Principale";
            this.RetourLbl.Click += new System.EventHandler(this.RetourLbl_Click);
            // 
            // ResetBtn
            // 
            this.ResetBtn.FlatAppearance.BorderColor = System.Drawing.Color.WhiteSmoke;
            this.ResetBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ResetBtn.Location = new System.Drawing.Point(669, 880);
            this.ResetBtn.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ResetBtn.Name = "ResetBtn";
            this.ResetBtn.Size = new System.Drawing.Size(125, 32);
            this.ResetBtn.TabIndex = 52;
            this.ResetBtn.Text = "Actualiser";
            this.ResetBtn.UseVisualStyleBackColor = true;
            this.ResetBtn.Click += new System.EventHandler(this.ResetBtn_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(709, 846);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(42, 27);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 57;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // SearchTb
            // 
            this.SearchTb.Location = new System.Drawing.Point(555, 437);
            this.SearchTb.Name = "SearchTb";
            this.SearchTb.Size = new System.Drawing.Size(301, 26);
            this.SearchTb.TabIndex = 58;
            this.SearchTb.TextChanged += new System.EventHandler(this.SearchTb_TextChanged);
            // 
            // SearchBtn
            // 
            this.SearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("SearchBtn.Image")));
            this.SearchBtn.Location = new System.Drawing.Point(862, 432);
            this.SearchBtn.Name = "SearchBtn";
            this.SearchBtn.Size = new System.Drawing.Size(59, 34);
            this.SearchBtn.TabIndex = 59;
            this.SearchBtn.UseVisualStyleBackColor = true;
            this.SearchBtn.Click += new System.EventHandler(this.SearchBtn_Click);
            // 
            // ResetSearchBtn
            // 
            this.ResetSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("ResetSearchBtn.Image")));
            this.ResetSearchBtn.Location = new System.Drawing.Point(927, 432);
            this.ResetSearchBtn.Name = "ResetSearchBtn";
            this.ResetSearchBtn.Size = new System.Drawing.Size(73, 34);
            this.ResetSearchBtn.TabIndex = 60;
            this.ResetSearchBtn.UseVisualStyleBackColor = true;
            this.ResetSearchBtn.Click += new System.EventHandler(this.ResetSearchBtn_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(475, 440);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 19);
            this.label7.TabIndex = 61;
            this.label7.Text = "Recherche:";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // Clients
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1478, 955);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.ResetSearchBtn);
            this.Controls.Add(this.SearchBtn);
            this.Controls.Add(this.SearchTb);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.ResetBtn);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.RetourLbl);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.AdrCliTb);
            this.Controls.Add(this.ClientListe);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.SupprimerBtn);
            this.Controls.Add(this.EnregistrerBtn);
            this.Controls.Add(this.ModifierBtn);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.NumPCliTb);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.TelCliTb);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.NomCliTb);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.Name = "Clients";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clients";
            this.Load += new System.EventHandler(this.Clients_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClientListe)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView ClientListe;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button SupprimerBtn;
        private System.Windows.Forms.Button EnregistrerBtn;
        private System.Windows.Forms.Button ModifierBtn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox NumPCliTb;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox TelCliTb;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox NomCliTb;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox AdrCliTb;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label RetourLbl;
        private System.Windows.Forms.Button ResetBtn;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TextBox SearchTb;
        private System.Windows.Forms.Button SearchBtn;
        private System.Windows.Forms.Button ResetSearchBtn;
        private System.Windows.Forms.Label label7;
    }
}