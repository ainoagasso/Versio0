using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using FlightLib;

namespace FlightSimulator
{
    public partial class DatosVueloForm : Form
    {
        private FlightPlanList listaVuelos;
        public DatosVueloForm(FlightPlanList Vuelos)
        {
            InitializeComponent();
            
                this.listaVuelos = Vuelos;

                tabladatos.Columns.Add("ColID", "Identificador");
                tabladatos.Columns.Add("ColVel", "Velocidad");
                tabladatos.Columns.Add("ColX", "X");
                tabladatos.Columns.Add("ColY", "Y");
                tabladatos.Columns.Add("ColCompany", "Compañía");
                tabladatos.Columns.Add("ColTel", "Teléfono");
                tabladatos.Columns.Add("ColEmail", "Email");

            if (this.listaVuelos != null)
            {
                BaseDeDades bd = new BaseDeDades();
                bd.Iniciar();
                int i = 0;
                while (i < this.listaVuelos.DameNum())
                {
                    FlightPlan plan = this.listaVuelos.GetFlightPlan(i);
                    Position pos = plan.GetCurrentPosition();
                    string company = plan.GetCompany();
                    tabladatos.Rows.Add(plan.GetId(), plan.GetVelocidad(), pos.GetX().ToString("F2"), pos.GetY().ToString("F2"), company, bd.GetTelefon(company), bd.GetEmail(company));
                    i++;
                }
                bd.Cerrar();
            }

        }
    

        

        private void tabladatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            FlightPlan vueloSeleccionado = listaVuelos.GetFlightPlan(e.RowIndex);
            lblTituloDistancias.Text = "📏 DISTÀNCIES DE SEPARACIÓ DES DE " + vueloSeleccionado.GetId() + " (" + vueloSeleccionado.GetCompany() + ")";

            string texto = "";
            int i = 0;
            while (i < listaVuelos.DameNum())
            {
                if (i != e.RowIndex)
                {
                    FlightPlan otroVuelo = listaVuelos.GetFlightPlan(i);
                    
                    double dist = vueloSeleccionado.GetCurrentPosition().Distancia(otroVuelo.GetCurrentPosition());

                    texto += "• Respecte a " + otroVuelo.GetId() + " (" + otroVuelo.GetCompany() + "):   " + Math.Round(dist, 2) + " unitats\n";
                }
                i++;
            }

            if (texto == "")
            {
                texto = "No hi ha altres vols actius al sector.";
            }

            lblDetalleDistancias.Text = texto;
        }

        private void DatosVueloForm_Load(object sender, EventArgs e)
        {
            tabladatos.Cursor = Cursors.Hand;

            if (tabladatos.Rows.Count > 0)
            {
                tabladatos_CellClick(tabladatos, new DataGridViewCellEventArgs(0, 0));
            }
        }
    }
}
