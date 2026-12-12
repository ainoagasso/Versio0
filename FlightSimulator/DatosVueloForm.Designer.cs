namespace FlightSimulator
{
    partial class DatosVueloForm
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
            tabladatos = new DataGridView();
            panel1 = new Panel();
            label1 = new Label();
            panelDistancias = new Panel();
            lblTituloDistancias = new Label();
            lbl = new Label();
            lblDetalleDistancias = new Label();
            ((System.ComponentModel.ISupportInitialize)tabladatos).BeginInit();
            panel1.SuspendLayout();
            panelDistancias.SuspendLayout();
            SuspendLayout();
            // 
            // tabladatos
            // 
            tabladatos.AllowUserToAddRows = false;
            tabladatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tabladatos.Location = new Point(25, 98);
            tabladatos.Name = "tabladatos";
            tabladatos.ReadOnly = true;
            tabladatos.RowHeadersWidth = 51;
            tabladatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabladatos.Size = new Size(855, 255);
            tabladatos.TabIndex = 0;
            tabladatos.CellClick += tabladatos_CellClick;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(902, 60);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(25, 17);
            label1.Name = "label1";
            label1.Size = new Size(403, 30);
            label1.TabIndex = 0;
            label1.Text = "📋 LLISTAT DE PLANS DE VOL ACTIUS";
            // 
            // panelDistancias
            // 
            panelDistancias.BackColor = Color.White;
            panelDistancias.BorderStyle = BorderStyle.FixedSingle;
            panelDistancias.Controls.Add(lblDetalleDistancias);
            panelDistancias.Controls.Add(lblTituloDistancias);
            panelDistancias.Location = new Point(25, 370);
            panelDistancias.Name = "panelDistancias";
            panelDistancias.Size = new Size(855, 150);
            panelDistancias.TabIndex = 2;
            // 
            // lblTituloDistancias
            // 
            lblTituloDistancias.AutoSize = true;
            lblTituloDistancias.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloDistancias.ForeColor = Color.MidnightBlue;
            lblTituloDistancias.Location = new Point(15, 12);
            lblTituloDistancias.Name = "lblTituloDistancias";
            lblTituloDistancias.Size = new Size(477, 21);
            lblTituloDistancias.TabIndex = 0;
            lblTituloDistancias.Text = "📏 DISTÀNCIES DE SEPARACIÓ (Selecciona un vol de la taula)";
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.MidnightBlue;
            lbl.Location = new Point(25, 70);
            lbl.Name = "lbl";
            lbl.Size = new Size(601, 20);
            lbl.TabIndex = 1;
            lbl.Text = "💡 Fes clic sobre qualsevol fila per consultar la seva distància respecte als altres vols.";
            // 
            // lblDetalleDistancias
            // 
            lblDetalleDistancias.Font = new Font("Segoe UI", 9.5F);
            lblDetalleDistancias.ForeColor = Color.DimGray;
            lblDetalleDistancias.Location = new Point(15, 38);
            lblDetalleDistancias.Name = "lblDetalleDistancias";
            lblDetalleDistancias.Size = new Size(820, 98);
            lblDetalleDistancias.TabIndex = 1;
            lblDetalleDistancias.Text = "label2";
            // 
            // DatosVueloForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(902, 533);
            Controls.Add(lbl);
            Controls.Add(panelDistancias);
            Controls.Add(panel1);
            Controls.Add(tabladatos);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DatosVueloForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Taula de Vols i Contactes ATC";
            Load += DatosVueloForm_Load;
            ((System.ComponentModel.ISupportInitialize)tabladatos).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelDistancias.ResumeLayout(false);
            panelDistancias.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView tabladatos;
        private Panel panel1;
        private Label label1;
        private Panel panelDistancias;
        private Label lblTituloDistancias;
        private Label lbl;
        private Label lblDetalleDistancias;
    }
}