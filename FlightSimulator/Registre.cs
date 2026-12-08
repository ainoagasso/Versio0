using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Data.SQLite;
using FlightLib;

namespace FlightSimulator
{
    public partial class Registre : Form
    {
        BaseDeDades base1 = new BaseDeDades();
        public string UsuarioLogueado = "";
        public Registre()
        {
            InitializeComponent();
        }

        private void Registre_Load(object sender, EventArgs e)
        {
            base1.Iniciar();
            textBoxContra.UseSystemPasswordChar = true; // Ens assegurem que comenci oculta
        }

        private void IniciarSessio_Click(object sender, EventArgs e)
        {
            string username = textBoxUsuari.Text;
            string contrasenya = textBoxContra.Text;

            // Comprovem si algun dels dos camps està buit (o només té espais)
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(contrasenya))
            {
                MessageBox.Show("Si us plau, introdueix un nom d'usuari i una contrasenya.");
                return;
            }

            int resultat = base1.IniciSessio(username, contrasenya);
            if (resultat == 1)
            {
                MessageBox.Show("Inici de sessió correcte.");
                UsuarioLogueado = username;
                base1.Cerrar();

                this.DialogResult = DialogResult.OK;
                this.Close();


            }
            else if (resultat == 2)
            {
                MessageBox.Show("Usuari o contrasenya incorrectes.");
            }
            else if (resultat == 0)
            {
                MessageBox.Show("No estaves registrat. Afegit com a nou usuari.");
                UsuarioLogueado = username;
                base1.Cerrar();

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void btnMostrarContra_Click(object sender, EventArgs e)
        {
            if (textBoxContra.UseSystemPasswordChar == true)
            {
                // Mostrem la contrasenya
                textBoxContra.UseSystemPasswordChar = false;
                btnMostrarContra.Text = "🔒";
            }
            else
            {
                // Tornem a amagar la contrasenya
                textBoxContra.UseSystemPasswordChar = true;
                btnMostrarContra.Text = "👁";
            }
        }
    }
}
