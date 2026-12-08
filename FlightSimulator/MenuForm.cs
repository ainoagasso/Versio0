using FlightLib;
using System.Numerics;

namespace FlightSimulator
{
    public partial class MenuForm : Form
    {
        private FlightPlanList listaVuelos = new FlightPlanList();

        private string usuarioActual = "";
        private bool vuelosCargados = false;
        private bool parametrosConfigurados = false;
        private double distanciaSeguridad = 50;
        private double tiempoCiclo = 10;
        public MenuForm()
        {
            InitializeComponent();
        }
        public MenuForm(string username)
        {
            InitializeComponent();
            this.usuarioActual = username;
            ActualizarBarraEstado();
        }
        private void ConfigurarTarjeta(Panel panel, EventHandler accionClick)
        {
            // Quan cliques o passes el ratolí pel panel
            panel.Click += accionClick;
            panel.MouseEnter += (s, e) => { panel.BackColor = Color.AliceBlue; };
            panel.MouseLeave += (s, e) => { panel.BackColor = Color.White; };

            // Quan cliques o passes el ratolí pels elements de dins (icona i textos)
            int i = 0;
            while (i < panel.Controls.Count)
            {
                Control hijo = panel.Controls[i];
                hijo.Click += accionClick;
                hijo.MouseEnter += (s, e) => { panel.BackColor = Color.AliceBlue; };
                hijo.MouseLeave += (s, e) => { panel.BackColor = Color.White; };
                i++;
            }
        }

        private void ActualizarBarraEstado()
        {
            string textoVuelos = "Vols: Pendents";
            if (vuelosCargados)
            {
                textoVuelos = "Vols carregats: " + listaVuelos.DameNum();
            }

            string textoParametros = "Paràmetres: Pendents";
            if (parametrosConfigurados)
            {
                textoParametros = "Dist. Seguretat: " + distanciaSeguridad + " | Cicle: " + tiempoCiclo + "s";
            }

            lblEstatUsuari.Text = "● " + textoVuelos + "   |   " + textoParametros + "   |   Usuari: " + usuarioActual;
        }

        private void parámetrosDeSeguridadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ParametrosForm ventanaParam = new ParametrosForm();

            if (ventanaParam.ShowDialog() == DialogResult.OK)
            {

                this.distanciaSeguridad = ventanaParam.GetDistanciaSeguridad();
                this.tiempoCiclo = ventanaParam.GetTiempoCiclo();
                parametrosConfigurados = true;
                ActualizarBarraEstado();
            }
        }


        private void MenuForm_Load_1(object sender, EventArgs e)
        {
            ConfigurarTarjeta(cardCargar, cardCargar_Click);
            ConfigurarTarjeta(cardSimular, cardSimular_Click);
            ConfigurarTarjeta(cardCompanyies, cardCompanyies_Click);
        }

        private void oPCIONESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            parámetrosDeSeguridadToolStripMenuItem_Click(sender, e);
        }

        private void tancarSessióToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void cardCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Ficheros de texto|*.txt";

            //obre directament on s'executa el programa
            string rutaCarpeta = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\..\..")); //en aquest cas ha de pujar 4 cops des de bin/debug
            dialogo.InitialDirectory = rutaCarpeta;

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                int resultado = listaVuelos.CargarFichero(dialogo.FileName);

                if (resultado == 0)
                {
                    MessageBox.Show("Se han cargado " + listaVuelos.DameNum() + " vuelos correctamente.");
                    vuelosCargados = true;
                    ActualizarBarraEstado();

                }
                else if (resultado == -1)
                {
                    MessageBox.Show("Error: El fichero no existe.");
                }
                else if (resultado == -2)
                {
                    MessageBox.Show("Error: El formato de los datos es incorrecto.");
                }
                else if (resultado == -3)
                {
                    MessageBox.Show("Error: El fichero está vacío.");
                }
            }
        }

        private void cardSimular_Click(object sender, EventArgs e)
        {
            if (listaVuelos != null && listaVuelos.DameNum() > 0)
            {
                SimulationForm simForm = new SimulationForm(listaVuelos, tiempoCiclo, distanciaSeguridad);
                simForm.Show();
            }
            else
            {
                MessageBox.Show("Primer has d'introduir els plans de vol des del menú!");
            }
        }

        private void cardCompanyies_Click(object sender, EventArgs e)
        {
            CompanyiesForm form = new CompanyiesForm();
            form.ShowDialog();
        }


    }
}
