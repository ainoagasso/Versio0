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
            SuspendLayout();
            // 
            // textBoxUsuari
            // 
            textBoxUsuari.Location = new Point(193, 127);
            textBoxUsuari.Margin = new Padding(2);
            textBoxUsuari.Name = "textBoxUsuari";
            textBoxUsuari.Size = new Size(125, 27);
            textBoxUsuari.TabIndex = 0;
            // 
            // textBoxContra
            // 
            textBoxContra.Location = new Point(193, 176);
            textBoxContra.Margin = new Padding(2);
            textBoxContra.Name = "textBoxContra";
            textBoxContra.Size = new Size(125, 27);
            textBoxContra.TabIndex = 1;
            textBoxContra.UseSystemPasswordChar = true;
            // 
            // labelUsuari
            // 
            labelUsuari.AutoSize = true;
            labelUsuari.Location = new Point(94, 129);
            labelUsuari.Margin = new Padding(2, 0, 2, 0);
            labelUsuari.Name = "labelUsuari";
            labelUsuari.Size = new Size(78, 20);
            labelUsuari.TabIndex = 2;
            labelUsuari.Text = "Username:";
            // 
            // labelContra
            // 
            labelContra.AutoSize = true;
            labelContra.Location = new Point(79, 178);
            labelContra.Margin = new Padding(2, 0, 2, 0);
            labelContra.Name = "labelContra";
            labelContra.Size = new Size(93, 20);
            labelContra.TabIndex = 3;
            labelContra.Text = "Contrasenya:";
            // 
            // IniciarSessio
            // 
            IniciarSessio.Location = new Point(193, 242);
            IniciarSessio.Margin = new Padding(2);
            IniciarSessio.Name = "IniciarSessio";
            IniciarSessio.Size = new Size(122, 29);
            IniciarSessio.TabIndex = 5;
            IniciarSessio.Text = "Iniciar Sessió";
            IniciarSessio.UseVisualStyleBackColor = true;
            IniciarSessio.Click += IniciarSessio_Click;
            // 
            // btnMostrarContra
            // 
            btnMostrarContra.Font = new Font("Segoe UI Emoji", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMostrarContra.Location = new Point(323, 175);
            btnMostrarContra.Name = "btnMostrarContra";
            btnMostrarContra.Size = new Size(30, 29);
            btnMostrarContra.TabIndex = 6;
            btnMostrarContra.Text = "👁\r\n";
            btnMostrarContra.UseVisualStyleBackColor = true;
            btnMostrarContra.Click += btnMostrarContra_Click;
            // 
            // Registre
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(447, 385);
            Controls.Add(btnMostrarContra);
            Controls.Add(IniciarSessio);
            Controls.Add(labelContra);
            Controls.Add(labelUsuari);
            Controls.Add(textBoxContra);
            Controls.Add(textBoxUsuari);
            Margin = new Padding(2);
            Name = "Registre";
            Text = "Registre";
            Load += Registre_Load;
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
    }
}