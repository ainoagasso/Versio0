namespace FlightSimulator
{
    partial class ParametrosForm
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
            lblDistancia = new Label();
            lblTiempoCiclo = new Label();
            txtDistancia = new TextBox();
            txtTiempoCiclo = new TextBox();
            btnAceptar = new Button();
            label1 = new Label();
            panel1 = new Panel();
            button1 = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblDistancia
            // 
            lblDistancia.AutoSize = true;
            lblDistancia.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDistancia.ForeColor = Color.MidnightBlue;
            lblDistancia.Location = new Point(15, 19);
            lblDistancia.Name = "lblDistancia";
            lblDistancia.Size = new Size(310, 23);
            lblDistancia.TabIndex = 0;
            lblDistancia.Text = "Distància de Seguretat (píxels/milles)";
            // 
            // lblTiempoCiclo
            // 
            lblTiempoCiclo.AutoSize = true;
            lblTiempoCiclo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTiempoCiclo.ForeColor = Color.MidnightBlue;
            lblTiempoCiclo.Location = new Point(15, 87);
            lblTiempoCiclo.Name = "lblTiempoCiclo";
            lblTiempoCiclo.Size = new Size(200, 23);
            lblTiempoCiclo.TabIndex = 1;
            lblTiempoCiclo.Text = "Temps de Cicle (segons)";
            // 
            // txtDistancia
            // 
            txtDistancia.Font = new Font("Segoe UI", 11F);
            txtDistancia.Location = new Point(15, 45);
            txtDistancia.Name = "txtDistancia";
            txtDistancia.Size = new Size(265, 32);
            txtDistancia.TabIndex = 2;
            // 
            // txtTiempoCiclo
            // 
            txtTiempoCiclo.Font = new Font("Segoe UI", 11F);
            txtTiempoCiclo.Location = new Point(15, 113);
            txtTiempoCiclo.Name = "txtTiempoCiclo";
            txtTiempoCiclo.Size = new Size(265, 32);
            txtTiempoCiclo.TabIndex = 3;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(393, 388);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(106, 33);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;

            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(0, 20);
            label1.Name = "label1";
            label1.Size = new Size(404, 30);
            label1.TabIndex = 5;
            label1.Text = "PARÀMETRES DE SIMULACIÓ";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(lblTiempoCiclo);
            panel1.Controls.Add(txtTiempoCiclo);
            panel1.Controls.Add(lblDistancia);
            panel1.Controls.Add(txtDistancia);
            panel1.Location = new Point(37, 65);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 230);
            panel1.TabIndex = 6;
            // 
            // button1
            // 
            button1.BackColor = Color.MidnightBlue;
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(30, 165);
            button1.Name = "button1";
            button1.Size = new Size(265, 38);
            button1.TabIndex = 4;
            button1.Text = "Aceptar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // ParametrosForm
            // 
            AcceptButton = btnAceptar;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(402, 313);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(btnAceptar);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ParametrosForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paràmetres de Simulació";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblDistancia;
        private Label lblTiempoCiclo;
        private TextBox txtDistancia;
        private TextBox txtTiempoCiclo;
        private Button btnAceptar;
        private Label label1;
        private Panel panel1;
        private Button button1;
    }
}