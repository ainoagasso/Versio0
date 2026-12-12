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
                txtNom.Text = "";
                txtTelefon.Text = "";
                txtEmail.Text = "";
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
            string nomAEliminar = "";

            // 1. Si hi ha una fila seleccionada a la taula, agafem el nom de la primera columna (Nom)
            if (tablaCompanyies.SelectedRows.Count > 0)
            {
                nomAEliminar = tablaCompanyies.SelectedRows[0].Cells[0].Value.ToString();
            }
            // 2. Si només hi ha una cel·la clicada però no la fila sencera
            else if (tablaCompanyies.CurrentRow != null)
            {
                nomAEliminar = tablaCompanyies.CurrentRow.Cells[0].Value.ToString();
            }
            // 3. Com a alternativa, si l'usuari ho ha escrit al quadre de text
            else if (txtNom.Text.Trim() != "")
            {
                nomAEliminar = txtNom.Text.Trim();
            }

            if (nomAEliminar == "")
            {
                MessageBox.Show("Selecciona una companyia de la taula per eliminar-la.");
                return;
            }

            // Demanem confirmació abans d'esborrar
            DialogResult resp = MessageBox.Show(
                "Segur que vols eliminar " + nomAEliminar + " de la base de dades?",
                "Confirmar eliminació",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                int r=bd.EliminarCompania(nomAEliminar); 
                

                if (r==0)
                {
                    MessageBox.Show("Companyia eliminada correctament.");
                    MostrarCompanyies(); 
                }
                else if (r==1)
                {
                    MessageBox.Show("Aquesta companyia no existeix.");
                }
                else
                {
                    MessageBox.Show("Error de base de dades.");
                }
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void CompanyiesForm_Load_1(object sender, EventArgs e)
        {
            bd.Iniciar();
            MostrarCompanyies();
            tablaCompanyies.EnableHeadersVisualStyles = false;
            tablaCompanyies.ColumnHeadersDefaultCellStyle.BackColor = Color.MidnightBlue;
            tablaCompanyies.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tablaCompanyies.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            tablaCompanyies.ColumnHeadersHeight = 32;
        }
    }
}
