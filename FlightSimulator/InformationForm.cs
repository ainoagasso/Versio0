using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace FlightSimulator
{
    public partial class InformationForm : Form
    {
        FlightPlan plan;
        public InformationForm(FlightPlan plan)
        {
            InitializeComponent();
            this.plan = plan;
        }

        private void InformationForm_Load(object sender, EventArgs e)
        {
            if (plan != null)
            {
                lblId.Text= "✈ FITXA DEL VOL: " + plan.GetId();
                lblInitialPosition.Text = string.Format("({0:F2}, {1:F2})", plan.GetInitialPosition().GetX(), plan.GetInitialPosition().GetY());
                lblCurrentPosition.Text = string.Format("({0:F2}, {1:F2})", plan.GetCurrentPosition().GetX(), plan.GetCurrentPosition().GetY());
                lblFinalPosition.Text = string.Format("({0:F2}, {1:F2})", plan.GetFinalPosition().GetX(), plan.GetFinalPosition().GetY());
                lblVelocidad.Text = plan.GetVelocidad().ToString("F2") + "kt";
                if (plan.HasArrived())
                {
                    lblEstadoVuelo.Text = "● Aterrat al destí";
                    lblEstadoVuelo.ForeColor = Color.MidnightBlue;
                }
                else
                {
                    lblEstadoVuelo.Text = "● En vol actiu";
                    lblEstadoVuelo.ForeColor = Color.SeaGreen;

                }

                lblCompany.Text = "Operat per: " + plan.GetCompany();
                BaseDeDades db = new BaseDeDades();
                db.Iniciar();
                string telefon = db.GetTelefon(plan.GetCompany());
                string email = db.GetEmail(plan.GetCompany());
                db.Cerrar();

                if (telefon == "")
                {
                    lblTelefon.Text = "No registrat a la base de dades";
                    lblTelefon.ForeColor = Color.Gray;
                }
                else
                {
                    lblTelefon.Text = telefon;
                }

                if (email == "")
                {
                    lblEmail.Text = "No registrat a la base de dades";
                    lblEmail.ForeColor = Color.Gray;
                }
                else
                {
                    lblEmail.Text = email;
                }
            }

        }
    }
}
