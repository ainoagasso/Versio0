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
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).BeginInit();
            SuspendLayout();
            // 
            // tablaCompanyies
            // 
            tablaCompanyies.AllowUserToAddRows = false;
            tablaCompanyies.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tablaCompanyies.Location = new Point(63, 145);
            tablaCompanyies.Name = "tablaCompanyies";
            tablaCompanyies.ReadOnly = true;
            tablaCompanyies.RowHeadersWidth = 51;
            tablaCompanyies.Size = new Size(401, 242);
            tablaCompanyies.TabIndex = 0;
            // 
            // btnInsertar
            // 
            btnInsertar.Location = new Point(119, 67);
            btnInsertar.Name = "btnInsertar";
            btnInsertar.Size = new Size(94, 29);
            btnInsertar.TabIndex = 1;
            btnInsertar.Text = "Insertar";
            btnInsertar.UseVisualStyleBackColor = true;
            btnInsertar.Click += btnInsertar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(301, 67);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(492, 178);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(125, 27);
            txtNom.TabIndex = 3;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(492, 252);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(125, 27);
            txtTelefon.TabIndex = 4;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(492, 343);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(495, 155);
            label1.Name = "label1";
            label1.Size = new Size(64, 20);
            label1.TabIndex = 6;
            label1.Text = "Nombre";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(492, 229);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 7;
            label2.Text = "Teléfono";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(492, 320);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 8;
            label3.Text = "Email";
            // 
            // CompanyiesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(txtTelefon);
            Controls.Add(txtNom);
            Controls.Add(btnEliminar);
            Controls.Add(btnInsertar);
            Controls.Add(tablaCompanyies);
            Name = "CompanyiesForm";
            Text = "Form1";
            FormClosed += CompanyiesForm_FormClosed;
            Load += CompanyiesForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)tablaCompanyies).EndInit();
            ResumeLayout(false);
            PerformLayout();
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
    }
}