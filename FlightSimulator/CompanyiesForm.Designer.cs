namespace FlightSimulator
{
    partial class CompanyiesForm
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
            tablaCompanyies = new DataGridView();
            btnInsertar = new Button();
            btnEliminar = new Button();
            txtNom = new TextBox();
            txtTelefon = new TextBox();
            txtEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            label4 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tablaCompanyies
            // 
            tablaCompanyies.AllowUserToAddRows = false;
            tablaCompanyies.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tablaCompanyies.BackgroundColor = Color.White;
            tablaCompanyies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaCompanyies.Location = new Point(25, 90);
            tablaCompanyies.MultiSelect = false;
            tablaCompanyies.Name = "tablaCompanyies";
            tablaCompanyies.ReadOnly = true;
            tablaCompanyies.RowHeadersVisible = false;
            tablaCompanyies.RowHeadersWidth = 51;
            tablaCompanyies.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tablaCompanyies.Size = new Size(470, 295);
            tablaCompanyies.TabIndex = 0;
            // 
            // btnInsertar
            // 
            btnInsertar.BackColor = Color.MidnightBlue;
            btnInsertar.Cursor = Cursors.Hand;
            btnInsertar.FlatAppearance.BorderSize = 0;
            btnInsertar.FlatStyle = FlatStyle.Flat;
            btnInsertar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInsertar.ForeColor = Color.White;
            btnInsertar.Location = new Point(20, 255);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(220, 56);
            btnInsertar.TabIndex = 1;
            btnInsertar.Text = "➕ Afegir a la Base de Dades";
            btnInsertar.UseVisualStyleBackColor = false;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.White;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.Crimson;
            btnEliminar.Location = new Point(25, 391);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(470, 43);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "🗑 Eliminar Companyia Seleccionada";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtNom
            // 
            txtNom.Font = new Font("Segoe UI", 10F);
            txtNom.Location = new Point(20, 76);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(220, 30);
            txtNom.TabIndex = 3;
            // 
            // txtTelefon
            // 
            txtTelefon.Font = new Font("Segoe UI", 10F);
            txtTelefon.Location = new Point(20, 136);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(220, 30);
            txtTelefon.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(20, 196);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(220, 30);
            txtEmail.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(20, 55);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 6;
            label1.Text = "Nom de l'Aerolínia";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(20, 115);
            label2.Name = "label2";
            label2.Size = new Size(148, 20);
            label2.TabIndex = 7;
            label2.Text = "Telèfon de Contacte";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(20, 175);
            label3.Name = "label3";
            label3.Size = new Size(128, 20);
            label3.TabIndex = 8;
            label3.Text = "Correu Electrònic";
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(label4);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(802, 65);
            panel1.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label4.ForeColor = Color.White;
            label4.Location = new Point(25, 20);
            label4.Name = "label4";
            label4.Size = new Size(349, 30);
            label4.TabIndex = 0;
            label4.Text = "GESTIÓ DE COMPANYIES AÈRIES";
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(txtNom);
            panel2.Controls.Add(txtEmail);
            panel2.Controls.Add(btnInsertar);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(txtTelefon);
            panel2.Location = new Point(515, 90);
            panel2.Name = "panel2";
            panel2.Size = new Size(265, 344);
            panel2.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.MidnightBlue;
            label5.Location = new Point(20, 18);
            label5.Name = "label5";
            label5.Size = new Size(174, 23);
            label5.TabIndex = 9;
            label5.Text = "AFEGIR COMPANYIA";
            // 
            // CompanyiesForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(802, 443);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnEliminar);
            Controls.Add(tablaCompanyies);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CompanyiesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Directori de Companyies Aèries";
            FormClosed += CompanyiesForm_FormClosed;
            Load += CompanyiesForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tablaCompanyies;
        private Button btnInsertar;
        private Button btnEliminar;
        private TextBox txtNom;
        private TextBox txtTelefon;
        private TextBox txtEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private Panel panel1;
        private Label label4;
        private Panel panel2;
        private Label label5;
    }
}