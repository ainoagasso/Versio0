namespace FlightSimulator
{
    partial class SimulationForm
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
            components = new System.ComponentModel.Container();
            panelMap = new Panel();
            Mover = new Button();
            auto = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            datos = new Button();
            labelAlarma = new Label();
            PrediccionConflicto = new Button();
            Reset = new Button();
            numVelocidad = new NumericUpDown();
            btnUndo = new Button();
            cmbVuelos = new ComboBox();
            btnGuardar = new Button();
            btnInformeCambios = new Button();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            panel3 = new Panel();
            label3 = new Label();
            panel4 = new Panel();
            lblTiempoVuelos = new Label();
            lblEstadoAlarma = new Label();
            lblCoordenadas = new Label();
            ((System.ComponentModel.ISupportInitialize)numVelocidad).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panelMap
            // 
            panelMap.BackColor = Color.White;
            panelMap.BorderStyle = BorderStyle.FixedSingle;
            panelMap.Location = new Point(256, 15);
            panelMap.Name = "panelMap";
            panelMap.Size = new Size(843, 716);
            panelMap.TabIndex = 0;
            panelMap.Paint += panelMap_Paint;
            panelMap.MouseMove += panelMap_MouseMove;
            // 
            // Mover
            // 
            Mover.BackColor = Color.WhiteSmoke;
            Mover.FlatAppearance.BorderColor = Color.LightSteelBlue;
            Mover.FlatStyle = FlatStyle.Flat;
            Mover.ForeColor = Color.MidnightBlue;
            Mover.Location = new Point(13, 98);
            Mover.Name = "Mover";
            Mover.Size = new Size(98, 34);
            Mover.TabIndex = 2;
            Mover.Text = "⏭ Pas";
            Mover.UseVisualStyleBackColor = false;
            Mover.Click += Mover_Click;
            // 
            // auto
            // 
            auto.BackColor = Color.MidnightBlue;
            auto.FlatAppearance.BorderSize = 0;
            auto.FlatStyle = FlatStyle.Flat;
            auto.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            auto.ForeColor = Color.White;
            auto.Location = new Point(14, 54);
            auto.Name = "auto";
            auto.Size = new Size(205, 38);
            auto.TabIndex = 7;
            auto.Text = "▶ Iniciar Automàtic";
            auto.UseVisualStyleBackColor = false;
            auto.Click += auto_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // datos
            // 
            datos.BackColor = Color.AliceBlue;
            datos.FlatAppearance.BorderColor = Color.LightSteelBlue;
            datos.FlatStyle = FlatStyle.Flat;
            datos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            datos.ForeColor = Color.MidnightBlue;
            datos.Location = new Point(13, 92);
            datos.Name = "datos";
            datos.Size = new Size(205, 34);
            datos.TabIndex = 8;
            datos.Text = "📋 Taula de Vols";
            datos.UseVisualStyleBackColor = false;
            datos.Click += datos_Click;
            // 
            // labelAlarma
            // 
            labelAlarma.AutoSize = true;
            labelAlarma.Font = new Font("Segoe UI", 12F);
            labelAlarma.ForeColor = Color.Red;
            labelAlarma.Location = new Point(647, 0);
            labelAlarma.Margin = new Padding(2, 0, 2, 0);
            labelAlarma.Name = "labelAlarma";
            labelAlarma.Size = new Size(0, 28);
            labelAlarma.TabIndex = 9;
            // 
            // PrediccionConflicto
            // 
            PrediccionConflicto.BackColor = Color.AliceBlue;
            PrediccionConflicto.FlatAppearance.BorderColor = Color.MidnightBlue;
            PrediccionConflicto.FlatStyle = FlatStyle.Flat;
            PrediccionConflicto.ForeColor = Color.MidnightBlue;
            PrediccionConflicto.Location = new Point(15, 56);
            PrediccionConflicto.Margin = new Padding(2);
            PrediccionConflicto.Name = "PrediccionConflicto";
            PrediccionConflicto.Size = new Size(205, 34);
            PrediccionConflicto.TabIndex = 10;
            PrediccionConflicto.Text = "📡 Predicció Conflictes";
            PrediccionConflicto.UseVisualStyleBackColor = false;
            PrediccionConflicto.Click += PrediccionConflicto_Click;
            // 
            // Reset
            // 
            Reset.BackColor = Color.WhiteSmoke;
            Reset.FlatAppearance.BorderColor = Color.LightCoral;
            Reset.FlatStyle = FlatStyle.Flat;
            Reset.ForeColor = Color.Crimson;
            Reset.Location = new Point(14, 138);
            Reset.Name = "Reset";
            Reset.Size = new Size(205, 32);
            Reset.TabIndex = 11;
            Reset.Text = "↺ Reiniciar Simulació";
            Reset.UseVisualStyleBackColor = false;
            Reset.Click += Reset_Click;
            // 
            // numVelocidad
            // 
            numVelocidad.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numVelocidad.Location = new Point(136, 55);
            numVelocidad.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numVelocidad.Name = "numVelocidad";
            numVelocidad.Size = new Size(82, 30);
            numVelocidad.TabIndex = 13;
            numVelocidad.ValueChanged += numVelocidad_ValueChanged;
            // 
            // btnUndo
            // 
            btnUndo.BackColor = Color.WhiteSmoke;
            btnUndo.FlatAppearance.BorderColor = Color.LightSteelBlue;
            btnUndo.FlatStyle = FlatStyle.Flat;
            btnUndo.ForeColor = Color.MidnightBlue;
            btnUndo.Location = new Point(120, 98);
            btnUndo.Name = "btnUndo";
            btnUndo.Size = new Size(98, 34);
            btnUndo.TabIndex = 11;
            btnUndo.Text = "↩ Desfer";
            btnUndo.UseVisualStyleBackColor = false;
            btnUndo.Click += btnUndo_Click;
            // 
            // cmbVuelos
            // 
            cmbVuelos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVuelos.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbVuelos.FormattingEnabled = true;
            cmbVuelos.Location = new Point(15, 55);
            cmbVuelos.Name = "cmbVuelos";
            cmbVuelos.Size = new Size(115, 31);
            cmbVuelos.TabIndex = 20;
            cmbVuelos.SelectedIndexChanged += cmbVuelos_SelectedIndexChanged;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.MidnightBlue;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(15, 535);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(235, 38);
            btnGuardar.TabIndex = 21;
            btnGuardar.Text = "💾 Guardar i Sortir";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnInformeCambios
            // 
            btnInformeCambios.FlatAppearance.BorderColor = Color.LightSteelBlue;
            btnInformeCambios.FlatStyle = FlatStyle.Flat;
            btnInformeCambios.ForeColor = Color.MidnightBlue;
            btnInformeCambios.Location = new Point(15, 95);
            btnInformeCambios.Name = "btnInformeCambios";
            btnInformeCambios.Size = new Size(205, 34);
            btnInformeCambios.TabIndex = 22;
            btnInformeCambios.Text = "📄 Informe Canvis";
            btnInformeCambios.UseVisualStyleBackColor = true;
            btnInformeCambios.Click += btnInformeCambios_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(btnUndo);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(Mover);
            panel1.Controls.Add(auto);
            panel1.Controls.Add(Reset);
            panel1.Location = new Point(15, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(235, 185);
            panel1.TabIndex = 23;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.MidnightBlue;
            label1.Location = new Point(23, 17);
            label1.Name = "label1";
            label1.Size = new Size(188, 20);
            label1.TabIndex = 0;
            label1.Text = "CONTROL DE SIMULACIÓ";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(datos);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(cmbVuelos);
            panel2.Controls.Add(numVelocidad);
            panel2.Location = new Point(15, 212);
            panel2.Name = "panel2";
            panel2.Size = new Size(235, 150);
            panel2.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.MidnightBlue;
            label2.Location = new Point(45, 23);
            label2.Name = "label2";
            label2.Size = new Size(143, 20);
            label2.TabIndex = 0;
            label2.Text = "CONTROL DE VOLS";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(PrediccionConflicto);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(btnInformeCambios);
            panel3.Location = new Point(15, 374);
            panel3.Name = "panel3";
            panel3.Size = new Size(235, 145);
            panel3.TabIndex = 25;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.MidnightBlue;
            label3.Location = new Point(24, 20);
            label3.Name = "label3";
            label3.Size = new Size(181, 20);
            label3.TabIndex = 0;
            label3.Text = "SEGURETAT I INFORMES";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(lblTiempoVuelos);
            panel4.Controls.Add(lblEstadoAlarma);
            panel4.Controls.Add(lblCoordenadas);
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(0, 732);
            panel4.Name = "panel4";
            panel4.Padding = new Padding(15, 0, 15, 0);
            panel4.Size = new Size(1111, 34);
            panel4.TabIndex = 26;
            // 
            // lblTiempoVuelos
            // 
            lblTiempoVuelos.Dock = DockStyle.Fill;
            lblTiempoVuelos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTiempoVuelos.ForeColor = Color.MidnightBlue;
            lblTiempoVuelos.Location = new Point(65, 0);
            lblTiempoVuelos.Name = "lblTiempoVuelos";
            lblTiempoVuelos.Size = new Size(972, 34);
            lblTiempoVuelos.TabIndex = 2;
            lblTiempoVuelos.Text = "⏱ Temps: 0s  |  ✈ En vol: 0/0";
            lblTiempoVuelos.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblEstadoAlarma
            // 
            lblEstadoAlarma.AutoSize = true;
            lblEstadoAlarma.Dock = DockStyle.Right;
            lblEstadoAlarma.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEstadoAlarma.Location = new Point(1037, 0);
            lblEstadoAlarma.Name = "lblEstadoAlarma";
            lblEstadoAlarma.Size = new Size(59, 23);
            lblEstadoAlarma.TabIndex = 1;
            lblEstadoAlarma.Text = "label4";
            lblEstadoAlarma.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCoordenadas
            // 
            lblCoordenadas.AutoSize = true;
            lblCoordenadas.Dock = DockStyle.Left;
            lblCoordenadas.ForeColor = Color.DimGray;
            lblCoordenadas.Location = new Point(15, 0);
            lblCoordenadas.Name = "lblCoordenadas";
            lblCoordenadas.Size = new Size(50, 20);
            lblCoordenadas.TabIndex = 0;
            lblCoordenadas.Text = "label4";
            lblCoordenadas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SimulationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1111, 766);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnGuardar);
            Controls.Add(labelAlarma);
            Controls.Add(panelMap);
            Name = "SimulationForm";
            Text = "Flight Simulator";
            Load += SimulationForm_Load;
            ((System.ComponentModel.ISupportInitialize)numVelocidad).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelMap;
        private Button Mover;
        private Button auto;
        private System.Windows.Forms.Timer timer1;
        private Button datos;
        private Label labelAlarma;
        private Button PrediccionConflicto;
        private Button Reset;
        private NumericUpDown numVelocidad;
        private ComboBox cmbVuelos;
        private Button btnUndo;
        private Button btnGuardar;
        private Button btnInformeCambios;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private Panel panel3;
        private Label label3;
        private Panel panel4;
        private Label lblEstadoAlarma;
        private Label lblCoordenadas;
        private Label lblTiempoVuelos;
    }
}