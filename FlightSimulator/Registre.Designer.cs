namespace FlightSimulator
{
    partial class Registre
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
            textBoxUsuari = new TextBox();
            textBoxContra = new TextBox();
            labelUsuari = new Label();
            labelContra = new Label();
            IniciarSessio = new Button();
            btnMostrarContra = new Button();
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxUsuari
            // 
            textBoxUsuari.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxUsuari.Location = new Point(31, 61);
            textBoxUsuari.Margin = new Padding(2);
            textBoxUsuari.Name = "textBoxUsuari";
            textBoxUsuari.Size = new Size(363, 31);
            textBoxUsuari.TabIndex = 0;
            // 
            // textBoxContra
            // 
            textBoxContra.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxContra.Location = new Point(31, 126);
            textBoxContra.Margin = new Padding(2);
            textBoxContra.Name = "textBoxContra";
            textBoxContra.Size = new Size(322, 31);
            textBoxContra.TabIndex = 1;
            textBoxContra.UseSystemPasswordChar = true;
            // 
            // labelUsuari
            // 
            labelUsuari.AutoSize = true;
            labelUsuari.Location = new Point(31, 39);
            labelUsuari.Margin = new Padding(2, 0, 2, 0);
            labelUsuari.Name = "labelUsuari";
            labelUsuari.Size = new Size(78, 20);
            labelUsuari.TabIndex = 2;
            labelUsuari.Text = "Username:";
            // 
            // labelContra
            // 
            labelContra.AutoSize = true;
            labelContra.Location = new Point(31, 104);
            labelContra.Margin = new Padding(2, 0, 2, 0);
            labelContra.Name = "labelContra";
            labelContra.Size = new Size(93, 20);
            labelContra.TabIndex = 3;
            labelContra.Text = "Contrasenya:";
            // 
            // IniciarSessio
            // 
            IniciarSessio.BackColor = Color.DarkBlue;
            IniciarSessio.Cursor = Cursors.Hand;
            IniciarSessio.FlatAppearance.BorderSize = 0;
            IniciarSessio.FlatStyle = FlatStyle.Flat;
            IniciarSessio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            IniciarSessio.ForeColor = Color.White;
            IniciarSessio.Location = new Point(31, 179);
            IniciarSessio.Margin = new Padding(2);
            IniciarSessio.Name = "IniciarSessio";
            IniciarSessio.Size = new Size(363, 35);
            IniciarSessio.TabIndex = 5;
            IniciarSessio.Text = "Iniciar Sessió";
            IniciarSessio.UseVisualStyleBackColor = false;
            IniciarSessio.Click += IniciarSessio_Click;
            // 
            // btnMostrarContra
            // 
            btnMostrarContra.BackColor = SystemColors.Control;
            btnMostrarContra.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMostrarContra.ForeColor = SystemColors.ControlText;
            btnMostrarContra.Location = new Point(358, 126);
            btnMostrarContra.Name = "btnMostrarContra";
            btnMostrarContra.Size = new Size(36, 31);
            btnMostrarContra.TabIndex = 6;
            btnMostrarContra.Text = "👁";
            btnMostrarContra.UseVisualStyleBackColor = false;
            btnMostrarContra.Click += btnMostrarContra_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(57, 30);
            label1.Name = "label1";
            label1.Size = new Size(337, 38);
            label1.TabIndex = 7;
            label1.Text = "FLIGHT SIMULATOR ATC";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(68, 68);
            label2.Name = "label2";
            label2.Size = new Size(315, 20);
            label2.TabIndex = 8;
            label2.Text = "Accés al sistema de control i simulació de vols";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(IniciarSessio);
            panel1.Controls.Add(textBoxContra);
            panel1.Controls.Add(btnMostrarContra);
            panel1.Controls.Add(labelUsuari);
            panel1.Controls.Add(labelContra);
            panel1.Controls.Add(textBoxUsuari);
            panel1.Location = new Point(12, 116);
            panel1.Name = "panel1";
            panel1.Size = new Size(423, 241);
            panel1.TabIndex = 9;
            // 
            // Registre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(447, 385);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(2);
            MaximizeBox = false;
            Name = "Registre";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registre";
            Load += Registre_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxUsuari;
        private TextBox textBoxContra;
        private Label labelUsuari;
        private Label labelContra;
        private Button IniciarSessio;
        private Button btnMostrarContra;
        private Label label1;
        private Label label2;
        private Panel panel1;
    }
}