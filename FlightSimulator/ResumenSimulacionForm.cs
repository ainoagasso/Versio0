using System;
using System.Drawing;
using System.Windows.Forms;

namespace FlightSimulator
{
    public partial class ResumenSimulacionForm : Form
    {
        public ResumenSimulacionForm(double tiempoTotal, int totalVuelos, int conflictosDetectados, int cambiosVelocidad)
        {
            InitializeComponent();

            // Calculem la qualificació del controlador aeri segons les infraccions
            if (conflictosDetectados == 0)
            {
                lblNotaFinal.Text = "★ EXCEL·LENT (0 Infraccions ATC)";
                lblNotaFinal.ForeColor = Color.SeaGreen;
            }
            else if (conflictosDetectados <= 2)
            {
                lblNotaFinal.Text = "⚠ APROVAT AMB AVISOS";
                lblNotaFinal.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblNotaFinal.Text = "✖ MILLORABLE (Risc de Col·lisió)";
                lblNotaFinal.ForeColor = Color.Crimson;
            }

            // Muntem el text amb totes les estadístiques del torn
            lblStats.Text =
                "• Temps total d'operació:  " + tiempoTotal + " segons\n\n" +
                "• Vols gestionats amb èxit:  " + totalVuelos + " avions\n\n" +
                "• Infraccions de separació detectades:  " + conflictosDetectados + "\n\n" +
                "• Ajustos de velocitat realitzats:  " + cambiosVelocidad;
        }

        

        private void btnCerrar_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
