namespace FlightSimulator
{
    partial class InformationForm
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
            lblId = new Label();
            lblInitialPosition = new Label();
            lblCurrentPosition = new Label();
            lblFinalPosition = new Label();
            lblVelocidad = new Label();
            lblCompany = new Label();
            lblEmail = new Label();
            lblTelefon = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            lblEstadoVuelo = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            panel3 = new Panel();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.ForeColor = Color.White;
            lblId.Location = new Point(20, 10);
            lblId.Name = "lblId";
            lblId.Size = new Size(0, 25);
            lblId.TabIndex = 0;
            // 
            // lblInitialPosition
            // 
            lblInitialPosition.AutoSize = true;
            lblInitialPosition.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInitialPosition.ForeColor = Color.Black;
            lblInitialPosition.Location = new Point(172, 85);
            lblInitialPosition.Name = "lblInitialPosition";
            lblInitialPosition.Size = new Size(0, 20);
            lblInitialPosition.TabIndex = 1;
            // 
            // lblCurrentPosition
            // 
            lblCurrentPosition.AutoSize = true;
            lblCurrentPosition.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentPosition.ForeColor = Color.SeaGreen;
            lblCurrentPosition.Location = new Point(175, 120);
            lblCurrentPosition.Name = "lblCurrentPosition";
            lblCurrentPosition.Size = new Size(0, 20);
            lblCurrentPosition.TabIndex = 2;
            // 
            // lblFinalPosition
            // 
            lblFinalPosition.AutoSize = true;
            lblFinalPosition.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinalPosition.ForeColor = Color.Black;
            lblFinalPosition.Location = new Point(175, 155);
            lblFinalPosition.Name = "lblFinalPosition";
            lblFinalPosition.Size = new Size(0, 20);
            lblFinalPosition.TabIndex = 3;
            // 
            // lblVelocidad
            // 
            lblVelocidad.AutoSize = true;
            lblVelocidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVelocidad.ForeColor = Color.MidnightBlue;
            lblVelocidad.Location = new Point(175, 50);
            lblVelocidad.Name = "lblVelocidad";
            lblVelocidad.Size = new Size(0, 20);
            lblVelocidad.TabIndex = 4;
            // 
            // lblCompany
            // 
            lblCompany.AutoSize = true;
            lblCompany.ForeColor = Color.LightSteelBlue;
            lblCompany.Location = new Point(22, 38);
            lblCompany.Name = "lblCompany";
            lblCompany.Size = new Size(0, 20);
            lblCompany.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.ForeColor = Color.Black;
            lblEmail.Location = new Point(120, 95);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(0, 20);
            lblEmail.TabIndex = 7;
            // 
            // lblTelefon
            // 
            lblTelefon.AutoSize = true;
            lblTelefon.ForeColor = Color.Black;
            lblTelefon.Location = new Point(120, 56);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(0, 20);
            lblTelefon.TabIndex = 8;
            // 
            // panel1
            // 
            panel1.BackColor = Color.MidnightBlue;
            panel1.Controls.Add(lblId);
            panel1.Controls.Add(lblCompany);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(412, 65);
            panel1.TabIndex = 9;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblEstadoVuelo);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblFinalPosition);
            panel2.Controls.Add(lblVelocidad);
            panel2.Controls.Add(lblInitialPosition);
            panel2.Controls.Add(lblCurrentPosition);
            panel2.Location = new Point(20, 82);
            panel2.Name = "panel2";
            panel2.Size = new Size(374, 225);
            panel2.TabIndex = 10;
            // 
            // lblEstadoVuelo
            // 
            lblEstadoVuelo.AutoSize = true;
            lblEstadoVuelo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoVuelo.ForeColor = Color.SeaGreen;
            lblEstadoVuelo.Location = new Point(175, 190);
            lblEstadoVuelo.Name = "lblEstadoVuelo";
            lblEstadoVuelo.Size = new Size(0, 20);
            lblEstadoVuelo.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = Color.DimGray;
            label6.Location = new Point(18, 190);
            label6.Name = "label6";
            label6.Size = new Size(44, 20);
            label6.TabIndex = 12;
            label6.Text = "Estat:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.ForeColor = Color.DimGray;
            label5.Location = new Point(18, 155);
            label5.Name = "label5";
            label5.Size = new Size(96, 20);
            label5.TabIndex = 11;
            label5.Text = "Posició Destí:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.DimGray;
            label4.Location = new Point(18, 120);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 11;
            label4.Text = "Posició actual:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.DimGray;
            label3.Location = new Point(18, 85);
            label3.Name = "label3";
            label3.Size = new Size(101, 20);
            label3.TabIndex = 6;
            label3.Text = "Posició Inicial:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(18, 50);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 5;
            label1.Text = "Velocitat actual:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(18, 14);
            label2.Name = "label2";
            label2.Size = new Size(181, 21);
            label2.TabIndex = 0;
            label2.Text = "TELEMATRIA I POSICIÓ";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label9);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(lblTelefon);
            panel3.Controls.Add(lblEmail);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(20, 322);
            panel3.Name = "panel3";
            panel3.Size = new Size(374, 145);
            panel3.TabIndex = 11;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.ForeColor = Color.DimGray;
            label9.Location = new Point(18, 95);
            label9.Name = "label9";
            label9.Size = new Size(49, 20);
            label9.TabIndex = 15;
            label9.Text = "Email:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.ForeColor = Color.DimGray;
            label8.Location = new Point(18, 56);
            label8.Name = "label8";
            label8.Size = new Size(61, 20);
            label8.TabIndex = 14;
            label8.Text = "Telèfon:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label7.ForeColor = Color.MidnightBlue;
            label7.Location = new Point(18, 14);
            label7.Name = "label7";
            label7.Size = new Size(218, 21);
            label7.TabIndex = 14;
            label7.Text = "CONTACTE DE L'AEROLÍNIA";
            // 
            // InformationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(412, 483);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "InformationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fitxa Tècnica del Vol";
            Load += InformationForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblId;
        private Label lblInitialPosition;
        private Label lblCurrentPosition;
        private Label lblFinalPosition;
        private Label lblVelocidad;
        private Label lblCompany;
        private Label label1;
        private Label lblEmail;
        private Label lblTelefon;
        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label lblEstadoVuelo;
        private Label label6;
        private Label label5;
        private Panel panel3;
        private Label label9;
        private Label label8;
        private Label label7;
    }
}