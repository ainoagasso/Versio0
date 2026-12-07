using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace FlightSimulator
{
    public partial class CompanyiesForm : Form
    {

        private BaseDeDades bd = new BaseDeDades();

        public CompanyiesForm()
        {
            InitializeComponent();

            tablaCompanyies.Columns.Add("ColNom", "Nom");
            tablaCompanyies.Columns.Add("ColTelefon", "Telèfon");
            tablaCompanyies.Columns.Add("ColEmail", "Email");
        }
        
        private void CompanyiesForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            bd.Cerrar();
        }
        private void MostrarCompanyies()
        {
            tablaCompanyies.Rows.Clear();
            DataTable dt = bd.GetCompanyies();
            int i = 0;
            while (i < dt.Rows.Count)
            {
                tablaCompanyies.Rows.Add(dt.Rows[i]["nom"], dt.Rows[i]["telefon"], dt.Rows[i]["email"]);
                i++;
            }
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (txtNom.Text == "")
            {
                MessageBox.Show("Escriu el nom de la companyia.");
                return;
            }
            int r = bd.InsertarCompania(txtNom.Text, txtTelefon.Text, txtEmail.Text);
            if (r == 0)
            {
                MessageBox.Show("Companyia afegida.");
                MostrarCompanyies();
            }
            else if (r == 1)
            {
                MessageBox.Show("Aquesta companyia ja existeix.");
            }
            else
            {
                MessageBox.Show("Error de base de dades.");
            }
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int r = bd.EliminarCompania(txtNom.Text);
            if (r == 0)
            {
                MessageBox.Show("Companyia eliminada.");
                MostrarCompanyies();
            }
            else if (r == 1)
            {
                MessageBox.Show("Aquesta companyia no existeix.");
            }
            else
            {
                MessageBox.Show("Error de base de dades.");
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CompanyiesForm_Load_1(object sender, EventArgs e)
        {
            bd.Iniciar();
            MostrarCompanyies();
        }
    }
}
