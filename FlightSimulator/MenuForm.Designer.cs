namespace FlightSimulator
{
    partial class MenuForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            oPCIONESToolStripMenuItem = new ToolStripMenuItem();
            tancarSessióToolStripMenuItem = new ToolStripMenuItem();
            panelBanner = new Panel();
            label2 = new Label();
            label1 = new Label();
            panelInferior = new Panel();
            lblEstatUsuari = new Label();
            cardCargar = new Panel();
            label4 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            cardSimular = new Panel();
            label5 = new Label();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            cardCompanyies = new Panel();
            label7 = new Label();
            label8 = new Label();
            pictureBox3 = new PictureBox();
            menuStrip1.SuspendLayout();
            panelBanner.SuspendLayout();
            panelInferior.SuspendLayout();
            cardCargar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            cardSimular.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            cardCompanyies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { oPCIONESToolStripMenuItem, tancarSessióToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(722, 31);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // oPCIONESToolStripMenuItem
            // 
            oPCIONESToolStripMenuItem.BackColor = Color.WhiteSmoke;
            oPCIONESToolStripMenuItem.Font = new Font("Segoe UI", 10F);
            oPCIONESToolStripMenuItem.Name = "oPCIONESToolStripMenuItem";
            oPCIONESToolStripMenuItem.Size = new Size(109, 27);
            oPCIONESToolStripMenuItem.Text = "Paràmetres";
            oPCIONESToolStripMenuItem.Click += oPCIONESToolStripMenuItem_Click;
            // 
            // tancarSessióToolStripMenuItem
            // 
            tancarSessióToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            tancarSessióToolStripMenuItem.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tancarSessióToolStripMenuItem.Name = "tancarSessióToolStripMenuItem";
            tancarSessióToolStripMenuItem.Size = new Size(124, 27);
            tancarSessióToolStripMenuItem.Text = "Tancar Sessió";
            tancarSessióToolStripMenuItem.Click += tancarSessióToolStripMenuItem_Click;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.MidnightBlue;
            panelBanner.Controls.Add(label2);
            panelBanner.Controls.Add(label1);
            panelBanner.Dock = DockStyle.Top;
            panelBanner.Location = new Point(0, 31);
            panelBanner.Name = "panelBanner";
            panelBanner.Size = new Size(722, 95);
            panelBanner.TabIndex = 1;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.LightSteelBlue;
            label2.Location = new Point(0, 55);
            label2.Name = "label2";
            label2.Size = new Size(724, 25);
            label2.TabIndex = 1;
            label2.Text = "Carrega un pla de vol o gestiona les companyies aèries";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 20);
            label1.Name = "label1";
            label1.Size = new Size(724, 32);
            label1.TabIndex = 0;
            label1.Text = "BENVINGUT AL CENTRE DE CONTROL ATC";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelInferior
            // 
            panelInferior.BackColor = Color.White;
            panelInferior.Controls.Add(lblEstatUsuari);
            panelInferior.Dock = DockStyle.Bottom;
            panelInferior.Location = new Point(0, 401);
            panelInferior.Name = "panelInferior";
            panelInferior.Size = new Size(722, 32);
            panelInferior.TabIndex = 5;
            // 
            // lblEstatUsuari
            // 
            lblEstatUsuari.AutoSize = true;
            lblEstatUsuari.ForeColor = Color.DimGray;
            lblEstatUsuari.Location = new Point(15, 8);
            lblEstatUsuari.Name = "lblEstatUsuari";
            lblEstatUsuari.Size = new Size(318, 20);
            lblEstatUsuari.TabIndex = 0;
            lblEstatUsuari.Text = "● Estat: Base de dades connectada (usuaris.db)";
            // 
            // cardCargar
            // 
            cardCargar.BackColor = Color.White;
            cardCargar.BorderStyle = BorderStyle.FixedSingle;
            cardCargar.Controls.Add(label4);
            cardCargar.Controls.Add(label3);
            cardCargar.Controls.Add(pictureBox1);
            cardCargar.Cursor = Cursors.Hand;
            cardCargar.Location = new Point(45, 165);
            cardCargar.Name = "cardCargar";
            cardCargar.Size = new Size(195, 185);
            cardCargar.TabIndex = 6;
            cardCargar.Click += cardCargar_Click;
            // 
            // label4
            // 
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(10, 116);
            label4.Name = "label4";
            label4.Size = new Size(175, 42);
            label4.TabIndex = 2;
            label4.Text = "Importar fitxer de plans de vol";
            label4.TextAlign = ContentAlignment.TopCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(5, 88);
            label3.Name = "label3";
            label3.Size = new Size(185, 25);
            label3.TabIndex = 1;
            label3.Text = "Carregar Vols";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.fichero;
            pictureBox1.Location = new Point(71, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(52, 52);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // cardSimular
            // 
            cardSimular.BackColor = Color.White;
            cardSimular.BorderStyle = BorderStyle.FixedSingle;
            cardSimular.Controls.Add(label5);
            cardSimular.Controls.Add(label6);
            cardSimular.Controls.Add(pictureBox2);
            cardSimular.Cursor = Cursors.Hand;
            cardSimular.Location = new Point(265, 165);
            cardSimular.Name = "cardSimular";
            cardSimular.Size = new Size(195, 185);
            cardSimular.TabIndex = 7;
            cardSimular.Click += cardSimular_Click;
            // 
            // label5
            // 
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(10, 116);
            label5.Name = "label5";
            label5.Size = new Size(175, 42);
            label5.TabIndex = 2;
            label5.Text = "Obrir mapa i detectar conflictes";
            label5.TextAlign = ContentAlignment.TopCenter;
            // 
            // label6
            // 
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.ForeColor = Color.MidnightBlue;
            label6.Location = new Point(5, 88);
            label6.Name = "label6";
            label6.Size = new Size(185, 25);
            label6.TabIndex = 1;
            label6.Text = "Iniciar Simulació";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.controltower;
            pictureBox2.Location = new Point(71, 22);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(52, 52);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 0;
            pictureBox2.TabStop = false;
            // 
            // cardCompanyies
            // 
            cardCompanyies.BackColor = Color.White;
            cardCompanyies.BorderStyle = BorderStyle.FixedSingle;
            cardCompanyies.Controls.Add(label7);
            cardCompanyies.Controls.Add(label8);
            cardCompanyies.Controls.Add(pictureBox3);
            cardCompanyies.Cursor = Cursors.Hand;
            cardCompanyies.Location = new Point(485, 165);
            cardCompanyies.Name = "cardCompanyies";
            cardCompanyies.Size = new Size(195, 185);
            cardCompanyies.TabIndex = 7;
            cardCompanyies.Click += cardCompanyies_Click;
            // 
            // label7
            // 
            label7.ForeColor = Color.DimGray;
            label7.Location = new Point(10, 116);
            label7.Name = "label7";
            label7.Size = new Size(175, 42);
            label7.TabIndex = 2;
            label7.Text = "Consultar i editar dades de contacte";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // label8
            // 
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.ForeColor = Color.MidnightBlue;
            label8.Location = new Point(5, 88);
            label8.Name = "label8";
            label8.Size = new Size(185, 25);
            label8.TabIndex = 1;
            label8.Text = "Companyies";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = Properties.Resources.plane;
            pictureBox3.Location = new Point(71, 22);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(52, 52);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(722, 433);
            Controls.Add(cardCompanyies);
            Controls.Add(cardSimular);
            Controls.Add(cardCargar);
            Controls.Add(panelInferior);
            Controls.Add(panelBanner);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "MenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Flight Simulator - Panell de Control";
            Load += MenuForm_Load_1;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelBanner.ResumeLayout(false);
            panelInferior.ResumeLayout(false);
            panelInferior.PerformLayout();
            cardCargar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            cardSimular.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            cardCompanyies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem oPCIONESToolStripMenuItem;
        private Panel panelBanner;
        private Label label2;
        private Label label1;
        private Panel panelInferior;
        private Label lblEstatUsuari;
        private Panel cardCargar;
        private PictureBox pictureBox1;
        private Label label4;
        private Label label3;
        private Panel cardSimular;
        private Label label5;
        private Label label6;
        private PictureBox pictureBox2;
        private Panel cardCompanyies;
        private Label label7;
        private Label label8;
        private PictureBox pictureBox3;
        private ToolStripMenuItem tancarSessióToolStripMenuItem;
    }
}
