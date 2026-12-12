namespace FlightSimulator
{
    partial class ResumenSimulacionForm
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
            panel1 = new Panel();
            btnCerrar = new Button();
            lblStats = new Label();
            lblNotaFinal = new Label();
            lblTitulo = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnCerrar);
            panel1.Controls.Add(lblStats);
            panel1.Controls.Add(lblNotaFinal);
            panel1.Controls.Add(lblTitulo);
            panel1.Location = new Point(22, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(380, 331);
            panel1.TabIndex = 0;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.MidnightBlue;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(17, 276);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(340, 36);
            btnCerrar.TabIndex = 3;
            btnCerrar.Text = "Tancar Resum";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click_1;
            // 
            // lblStats
            // 
            lblStats.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStats.ForeColor = Color.DimGray;
            lblStats.Location = new Point(17, 118);
            lblStats.Name = "lblStats";
            lblStats.Size = new Size(340, 140);
            lblStats.TabIndex = 2;
            lblStats.Text = "label2";
            // 
            // lblNotaFinal
            // 
            lblNotaFinal.AutoSize = true;
            lblNotaFinal.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNotaFinal.ForeColor = Color.SeaGreen;
            lblNotaFinal.Location = new Point(37, 67);
            lblNotaFinal.Name = "lblNotaFinal";
            lblNotaFinal.Size = new Size(307, 31);
            lblNotaFinal.TabIndex = 1;
            lblNotaFinal.Text = "QUALIFICACIÓ: EXCEL·LENT";
            lblNotaFinal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.MidnightBlue;
            lblTitulo.Location = new Point(49, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(285, 28);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "RESUM OPERATIU DEL TORN";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ResumenSimulacionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(422, 363);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResumenSimulacionForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Informe Final del ATC";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label lblStats;
        private Label lblNotaFinal;
        private Label lblTitulo;
        private Button btnCerrar;
    }
}