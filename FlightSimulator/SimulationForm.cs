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
    public partial class SimulationForm : Form
    {
        private FlightPlanList listaVuelos;
        private List<VelocityChange> listaCambios = new List<VelocityChange>();
        private double tiempoCiclo;
        private double tiempoSimulado = 0;
        private int totalConflictosDetectados = 0;
        private int totalCambiosVelocidad = 0;
        private bool resumenMostrado = false;

        // crear una pila, on cada element es una llista de la posició i velocitat de tots els avions (ara mateix està buida)
        private Stack<FlightPlanList> historialEstados = new Stack<FlightPlanList>();

        int estado = 0; // 0 = parado, 1 = en ejecución
        private double distanciaSeguridad;

        public SimulationForm(FlightPlanList lista, double tiempoCiclo, double distanciaSeguridad)
        {
            InitializeComponent();
            this.listaVuelos = lista;
            this.tiempoCiclo = tiempoCiclo;
            this.distanciaSeguridad = distanciaSeguridad;
        }

        //llista dels picturebox que representen visualment cada avió al mapa
        private List<PictureBox> aviones = new List<PictureBox>();
        //guardem la imatge base de l'avió per poder-la rotar sense perdre qualitat
        private Image originalImage;
        private void ColocarAviones()
        {
            int i = 0;
            while (i < aviones.Count)
            {
                FlightPlan vuelo = (FlightPlan)aviones[i].Tag;
                int x = (int)vuelo.GetCurrentPosition().GetX() - (aviones[i].Width / 2);
                int y = (int)vuelo.GetCurrentPosition().GetY() - (aviones[i].Height / 2);
                aviones[i].Location = new Point(x, y);
                i++;
            }
        }
        private void SimulationForm_Load(object sender, EventArgs e)
        {
            timer1.Interval = 1000;

            originalImage = Properties.Resources.pinkairplane;
            cmbVuelos.Items.Clear();

            // Bucle para crear dinámicamente un PictureBox por cada vuelo de la lista
            int i = 0;
            while (i < listaVuelos.DameNum())
            {
                FlightPlan vuelo = listaVuelos.GetFlightPlan(i);
                cmbVuelos.Items.Add(vuelo.GetId()); //afegim el ID al desplegable perquè l'usuari el pugui triar

                PictureBox pb = new PictureBox();
                pb.Width = 60;
                pb.Height = 60;
                pb.Cursor = Cursors.Hand;
                pb.SizeMode = PictureBoxSizeMode.StretchImage;
                pb.BackColor = Color.Transparent;
                pb.Image = originalImage;
                pb.Tag = vuelo; // Guarda el vuelo asociado
                pb.Click += new EventHandler(Avion_Click); // Evento al hacer clic

                panelMap.Controls.Add(pb);
                aviones.Add(pb);
                HeadingAvio(pb, vuelo, originalImage);

                i++;
            }
            //seleccionem el primer vol per defecte
            if (cmbVuelos.Items.Count > 0)
            {
                cmbVuelos.SelectedIndex = 0;
            }

            ColocarAviones();
            ComprobarAlarmaConflicto();
            GestionarConflictoInicial();
            totalConflictosDetectados = 0;
            ActualizarBarraTiempo();
        }

        private void Mover_Click(object sender, EventArgs e)
        {
            if (listaVuelos.TodosHanLlegado())
            {
                MessageBox.Show("Tots els vols han arribat a la seva destinació");
                return;
            }
            GuardarEstadoActual();
            listaVuelos.Move(tiempoCiclo);
            tiempoSimulado += tiempoCiclo;
            
            ColocarAviones();
            ComprobarAlarmaConflicto();
            
            panelMap.Invalidate();
            ActualizarBarraTiempo();
        }
        private void Avion_Click(object sender, EventArgs e)
        {
            PictureBox pulsado = (PictureBox)sender;
            FlightPlan vuelo = (FlightPlan)pulsado.Tag;

            InformationForm info = new InformationForm(vuelo);
            info.ShowDialog();
        }

        //IA
        private void panelMap_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.FromArgb(248, 250, 253)); // Fons blanc-blavós molt net

            // 1. Quadrícula subtil de sector aeri + coordenades als marges
            Pen penCuadricula = new Pen(Color.FromArgb(225, 232, 240), 1);
            Font fontCoords = new Font("Segoe UI", 7.5f, FontStyle.Regular);
            Brush brushCoords = new SolidBrush(Color.FromArgb(140, 155, 175));

            int xLinea = 0;
            while (xLinea <= panelMap.Width)
            {
                g.DrawLine(penCuadricula, xLinea, 0, xLinea, panelMap.Height);
                if (xLinea > 0 && xLinea < panelMap.Width)
                    g.DrawString(xLinea.ToString(), fontCoords, brushCoords, xLinea + 3, 4);
                xLinea += 100;
            }

            int yLinea = 0;
            while (yLinea <= panelMap.Height)
            {
                g.DrawLine(penCuadricula, 0, yLinea, panelMap.Width, yLinea);
                if (yLinea > 0 && yLinea < panelMap.Height)
                    g.DrawString(yLinea.ToString(), fontCoords, brushCoords, 4, yLinea + 3);
                yLinea += 100;
            }
            penCuadricula.Dispose();
            fontCoords.Dispose();
            brushCoords.Dispose();

            // 2. Pinzells per a rutes (discontínues), punts de destinació i seguretat
            Pen penRutaPendiente = new Pen(Color.FromArgb(160, 180, 210), 1.5f);
            penRutaPendiente.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash; // Línia discontínua per al tram pendent

            Pen penRutaRecorrida = new Pen(Color.FromArgb(20, 45, 85), 2f); // Blau marí sòlid per al tram ja volat

            Pen penVerdeBorde = new Pen(Color.FromArgb(25, 135, 84), 1.8f);
            SolidBrush brushVerdeFondo = new SolidBrush(Color.FromArgb(28, 25, 135, 84)); // Cercle verd translúcid!

            Pen penRojoBorde = new Pen(Color.FromArgb(220, 53, 69), 2.2f);
            SolidBrush brushRojoFondo = new SolidBrush(Color.FromArgb(45, 220, 53, 69)); // Cercle vermell translúcid!

            Font fontCallsign = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            Font fontInfo = new Font("Segoe UI", 7.5f, FontStyle.Regular);

            string[] codigosAeropuertos = { "BCN", "MAD", "PMI", "AGP", "VLC", "BIO", "SVQ", "ALC" };
            int indiceCodigo = 0;

            int k = 0;
            while (k < listaVuelos.DameNum())
            {
                FlightPlan v = listaVuelos.GetFlightPlan(k);
                float origX = (float)v.GetInitialPosition().GetX();
                float origY = (float)v.GetInitialPosition().GetY();
                float destX = (float)v.GetFinalPosition().GetX();
                float destY = (float)v.GetFinalPosition().GetY();

                // Calculem l'angle de la ruta perquè la pista quedi alineada amb el vol!
                float angulo = (float)(Math.Atan2(destY - origY, destX - origX) * (180.0 / Math.PI));

                string iataOrigen = codigosAeropuertos[indiceCodigo % codigosAeropuertos.Length];
                indiceCodigo++;
                string iataDestino = codigosAeropuertos[indiceCodigo % codigosAeropuertos.Length];
                indiceCodigo++;

                DibujarAeropuerto(g, origX, origY, iataOrigen, angulo);
                DibujarAeropuerto(g, destX, destY, iataDestino, angulo);

                k++;
            }
            int i = 0;
            while (i < listaVuelos.DameNum())
            {
                FlightPlan vuelo = listaVuelos.GetFlightPlan(i);

                float origenX = (float)vuelo.GetInitialPosition().GetX();
                float origenY = (float)vuelo.GetInitialPosition().GetY();
                float actualX = (float)vuelo.GetCurrentPosition().GetX();
                float actualY = (float)vuelo.GetCurrentPosition().GetY();
                float finalX = (float)vuelo.GetFinalPosition().GetX();
                float finalY = (float)vuelo.GetFinalPosition().GetY();

                // Tram ja recorregut (sòlid blau marí) i tram pendent (discontinu)
                g.DrawLine(penRutaRecorrida, origenX, origenY, actualX, actualY);
                g.DrawLine(penRutaPendiente, actualX, actualY, finalX, finalY);

                // Comprovar conflicte
                bool conflicto = false;
                int j = 0;
                while (j < listaVuelos.DameNum())
                {
                    if (i != j && vuelo.Conflicto(listaVuelos.GetFlightPlan(j), distanciaSeguridad))
                    {
                        conflicto = true;
                        break;
                    }
                    j++;
                }

                // Zona de seguretat translúcida + vora nítida
                float radio = (float)distanciaSeguridad;
                if (conflicto)
                {
                    g.FillEllipse(brushRojoFondo, actualX - radio, actualY - radio, radio * 2, radio * 2);
                    g.DrawEllipse(penRojoBorde, actualX - radio, actualY - radio, radio * 2, radio * 2);
                }
                else
                {
                    g.FillEllipse(brushVerdeFondo, actualX - radio, actualY - radio, radio * 2, radio * 2);
                    g.DrawEllipse(penVerdeBorde, actualX - radio, actualY - radio, radio * 2, radio * 2);
                }

                // Etiqueta de radar (Data Block) al costat de l'avió amb fons semitransparent
                string linea1 = vuelo.GetId();
                string linea2 = vuelo.GetVelocidad() + " kt";
                float tagX = actualX + 22;
                float tagY = actualY - 22;

                // Línia fina que uneix l'avió amb la seva etiqueta
                g.DrawLine(Pens.Gray, actualX + 10, actualY - 10, tagX, tagY + 10);

                // Caixeta blanca amb vora fina perquè el text no es trepitgi mai amb l'avió ni les línies
                RectangleF rectTag = new RectangleF(tagX, tagY, 64, 30);
                g.FillRectangle(new SolidBrush(Color.FromArgb(230, 255, 255, 255)), rectTag);
                g.DrawRectangle(conflicto ? Pens.Crimson : Pens.LightSteelBlue, tagX, tagY, 64, 30);

                g.DrawString(linea1, fontCallsign, conflicto ? Brushes.Crimson : Brushes.MidnightBlue, tagX + 4, tagY + 2);
                g.DrawString(linea2, fontInfo, Brushes.DimGray, tagX + 4, tagY + 15);

                i++;
            }

            penRutaPendiente.Dispose();
            penRutaRecorrida.Dispose();
            penVerdeBorde.Dispose();
            brushVerdeFondo.Dispose();
            penRojoBorde.Dispose();
            brushRojoFondo.Dispose();
            fontCallsign.Dispose();
            fontInfo.Dispose();
        }
        private void DibujarAeropuerto(Graphics g, float x, float y, string codigoIATA, float anguloGrados)
        {
            // Guardem l'estat actual del llenç abans de rotar
            System.Drawing.Drawing2D.GraphicsState estadoOriginal = g.Save();

            // Movem l'origen al punt de l'aeroport i rotem la pista
            g.TranslateTransform(x, y);
            g.RotateTransform(anguloGrados);

            float largoPista = 44f;
            float anchoPista = 10f;

            // 1. Asfalt de la pista (gris fosc aeronàutic amb vora blanca)
            RectangleF rectPista = new RectangleF(-largoPista / 2f, -anchoPista / 2f, largoPista, anchoPista);
            g.FillRectangle(new SolidBrush(Color.FromArgb(45, 55, 72)), rectPista);
            g.DrawRectangle(Pens.White, -largoPista / 2f, -anchoPista / 2f, largoPista, anchoPista);

            // 2. Marques dels llindars (ratlles blanques als extrems)
            g.DrawLine(Pens.White, -largoPista / 2f + 3, -3, -largoPista / 2f + 3, 3);
            g.DrawLine(Pens.White, largoPista / 2f - 3, -3, largoPista / 2f - 3, 3);

            // 3. Línia central discontínua de la pista
            Pen penCentro = new Pen(Color.White, 1f);
            penCentro.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(penCentro, -largoPista / 2f + 6, 0, largoPista / 2f - 6, 0);
            penCentro.Dispose();

            // Restaurem la rotació perquè el text del codi IATA quedi sempre horitzontal
            g.Restore(estadoOriginal);

            // 4. Etiqueta amb el codi de l'aeroport (protegida perquè mai es talli als marges)
            Font fontIATA = new Font("Segoe UI", 8f, FontStyle.Bold);
            SizeF tamanoTexto = g.MeasureString(codigoIATA, fontIATA);

            float tagX = x - (tamanoTexto.Width / 2f);
            float tagY = y + 10f;

            // Si s'apropa massa a l'esquerra (X = 0), la clavem a 4 píxels del marge
            if (tagX < 4f)
            {
                tagX = 4f;
            }
            // Si s'apropa massa a la dreta, la tirem cap endins
            if (tagX + tamanoTexto.Width + 6f > panelMap.Width)
            {
                tagX = panelMap.Width - tamanoTexto.Width - 6f;
            }
            // Si l'aeroport és molt abaix i el text surt per sota, el posem a sobre de la pista
            if (tagY + tamanoTexto.Height + 2f > panelMap.Height)
            {
                tagY = y - tamanoTexto.Height - 12f;
            }

            g.FillRectangle(new SolidBrush(Color.FromArgb(20, 45, 85)), tagX - 3, tagY - 1, tamanoTexto.Width + 6, tamanoTexto.Height + 2);
            g.DrawString(codigoIATA, fontIATA, Brushes.White, tagX, tagY);
            fontIATA.Dispose();
        }
        private void auto_Click(object sender, EventArgs e)
        {

            if (estado == 0)
            {
                if (listaVuelos.TodosHanLlegado())
                {
                    MessageBox.Show("Tots els vols han arribat a la seva destinació");
                    return;
                }
                timer1.Start();
                estado = 1;
                auto.Text = "⏸ Parar";
                auto.BackColor = Color.Crimson;
            }
            else
            {
                timer1.Stop();
                estado = 0;
                auto.Text = "▶ Iniciar Automàtic";
                auto.BackColor = Color.MidnightBlue;
            }
            panelMap.Invalidate();
            panelMap.Update();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (listaVuelos.TodosHanLlegado())
            {
                timer1.Stop();
                estado = 0;
                auto.Text = "Automático";
                MessageBox.Show("Tots els vols han arribat a la seva destinació.");
            }
            else
            {
                GuardarEstadoActual();
                listaVuelos.Move(tiempoCiclo);
                tiempoSimulado += tiempoCiclo;
                
                ColocarAviones();
                ComprobarAlarmaConflicto();
                
                panelMap.Invalidate();
                ActualizarBarraTiempo();
            }
        }

        private void datos_Click(object sender, EventArgs e)
        {
            DatosVueloForm form = new DatosVueloForm(listaVuelos); //surt en vermell perquè s'arregla més endavant
            form.ShowDialog();
        }

        //Botó de predicció de conflicte, que comprova si els vols es trobaran en conflicte en el futur
        private void PrediccionConflicto_Click(object sender, EventArgs e)
        {
            if (HayConflictoPrevisto())
            {
                MessageBox.Show("Se prevé un conflicto.");
            }
            else
            {
                MessageBox.Show("No se prevén conflictos.");
            }
        }

        private void Reset_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            estado = 0;
            auto.Text = "Automático";

            listaVuelos.Restart();

            tiempoSimulado = 0;
            ActualizarBarraTiempo();
            ColocarAviones();
            ComprobarAlarmaConflicto();
            totalConflictosDetectados = 0;
            totalCambiosVelocidad = 0;
            resumenMostrado = false;
            historialEstados.Clear(); // Limpiar el historial al reiniciar la simulación
            listaCambios.Clear(); // Limpiar la lista de cambios al reiniciar la simulación
            panelMap.Invalidate();
            panelMap.Update();
        }


        private void HeadingAvio(PictureBox pb, FlightPlan vuelo, Image originalImg)
        {
            if (pb == null || vuelo == null || originalImg == null) return;
            //és la imatge original de l'avió que hi ha al PictureBox

            //Calculo la direcció de l'avió a partir de la posició inicial i final

            double dx = vuelo.GetFinalPosition().GetX() - vuelo.GetInitialPosition().GetX();
            double dy = vuelo.GetFinalPosition().GetY() - vuelo.GetInitialPosition().GetY();

            //Calculo l'angle de rotació a partir de la direcció
            double heading = Math.Atan2(dy, dx) * (180 / Math.PI) + 90; //el 180/Math.PI és per convertir de radians a graus

            Image imagenRotada = RotarAvio(originalImg, (float)heading, pb.Width, pb.Height);


            if (pb.Image != null && pb.Image != originalImg)
            {
                pb.Image.Dispose(); //destrueix imatge antiga
            }

            pb.SizeMode = PictureBoxSizeMode.Normal; //perquè no es deformi la imatge quan la girem
            pb.Image = imagenRotada;
        }

        private Image RotarAvio(Image imgplane, float heading, int anchoPb, int altoPb)
        {

            Bitmap bmp = new Bitmap(anchoPb, altoPb);

            using (Graphics g = Graphics.FromImage(bmp)) //creem un objecte gràfic a partir del bitmap
            {
                //activar les propietats de qualitat per a la rotació (que no surti pixelat)
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TranslateTransform(anchoPb / 2f, altoPb / 2f); //Movem el punt d'origen al centre de la imatge
                g.RotateTransform(heading); //girem la imatge segons l'angle de rotació

                float tamañoAvion = 35f;
                g.DrawImage(imgplane, -tamañoAvion / 2f, -tamañoAvion / 2f, tamañoAvion, tamañoAvion); //Dibuixem la imatge original centrada al bitmap amb les transformacions aplicades
            }
            return bmp;
        }

        private void panelMap_MouseMove(object sender, MouseEventArgs e)
        {
            lblCoordenadas.Text = $"📍 Posició Radar: ({e.X}, {e.Y})";
        }

        private void ComprobarAlarmaConflicto()
        {
            bool conflicte = false;
            for (int i = 0; i < listaVuelos.DameNum(); i++)
            {
                for (int j = i + 1; j < listaVuelos.DameNum(); j++)
                {
                    if (listaVuelos.GetFlightPlan(i).Conflicto(listaVuelos.GetFlightPlan(j), distanciaSeguridad))
                    {
                        conflicte = true;
                        break;
                    }
                }
                if (conflicte) break;
            }
            if (conflicte)
            {
                lblEstadoAlarma.Text = "⚠ ALERTA ATC: Conflicte Detectat";
                lblEstadoAlarma.ForeColor = Color.Red;
                totalConflictosDetectados++;
            }
            else
            {
                lblEstadoAlarma.Text = "● SISTEMA SEGUR: Sense Conflictes";
                lblEstadoAlarma.ForeColor = Color.SeaGreen;
            }
        }
        // Devuelve true si se prevé un conflicto entre algún par de vuelos
        private bool HayConflictoPrevisto()
        {
            for (int i = 0; i < listaVuelos.DameNum(); i++)
            {
                for (int j = i + 1; j < listaVuelos.DameNum(); j++)
                {
                    if (listaVuelos.GetFlightPlan(i).PredecirConflicto(listaVuelos.GetFlightPlan(i), listaVuelos.GetFlightPlan(j), distanciaSeguridad))
                    {
                        return true; //si que xocaran
                    }
                }
            }
            return false;
        }

        //IA
        private void GestionarConflictoInicial()
        {
            int i = 0;
            while (i < listaVuelos.DameNum())
            {
                bool conflictoResuelto = false;
                int j = i + 1;
                while (j < listaVuelos.DameNum())
                {
                    FlightPlan vuelo1 = listaVuelos.GetFlightPlan(i);
                    FlightPlan vuelo2 = listaVuelos.GetFlightPlan(j);

                    if (vuelo1.PredecirConflicto(vuelo1, vuelo2, distanciaSeguridad))
                    {
                        double velocidadOriginal = vuelo2.GetVelocidad();
                        double velocidadRecomendada = BuscarVelocidadSinConflicto(j); //busquem una velocitat que no xoqui amb cap avió de la llista

                        if (velocidadRecomendada > 0)
                        {
                            string mensaje = "Se prevé un conflicto entre " + vuelo1.GetId() + " y " + vuelo2.GetId() + ".\n\n" +
                                             "Recomendación: Cambiar la velocidad de " + vuelo2.GetId() +
                                             " de " + velocidadOriginal + " a " + velocidadRecomendada + ".\n\n" +
                                             "¿Deseas aplicar este cambio antes de iniciar?";

                            DialogResult respuesta = MessageBox.Show(mensaje, "Conflicto previsto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                            if (respuesta == DialogResult.Yes)
                            {
                                vuelo2.SetVelocidad(velocidadRecomendada);
                                listaCambios.Add(new VelocityChange(vuelo2.GetId(), vuelo2.GetCompany(), velocidadOriginal, velocidadRecomendada, "Resolución conflicto inicial"));

                                // Si el vuelo modificado es el que está seleccionado en el ComboBox, actualizamos el NumericUpDown
                                if (cmbVuelos.SelectedIndex == j)
                                {
                                    cargandoVelocidad = true;
                                    numVelocidad.Value = (decimal)velocidadRecomendada;
                                    cargandoVelocidad = false;
                                }

                                ComprobarAlarmaConflicto();
                                panelMap.Invalidate();

                                conflictoResuelto = true; //marquem que hem resolt el conflicte per tornar a revisar tota la llista des de 0
                                break;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Se prevé un conflicto entre " + vuelo1.GetId() + " y " + vuelo2.GetId() +
                                            ", pero no se ha encontrado una velocidad segura automática.");
                        }
                    }
                    j++;
                }
                //si l'usuari accepta el canvi de velocitat, tornem a començar la comprovació de conflictes des del principi, ja que potser ara hi ha un altre conflicte amb el nou canvi de velocitat
                if (conflictoResuelto)
                {
                    i = 0;
                }
                else
                {
                    i++;
                }
            }
        }

        // Comprova si el vol a l'índex 'indiceVuelo' té conflicte previst amb ALGUN altre vol de tota la llista
        private bool TieneConflictoConAlguno(int indiceVuelo)
        {
            FlightPlan vueloActual = listaVuelos.GetFlightPlan(indiceVuelo);
            int k = 0;
            while (k < listaVuelos.DameNum())
            {
                if (k != indiceVuelo)
                {
                    FlightPlan otroVuelo = listaVuelos.GetFlightPlan(k);
                    if (vueloActual.PredecirConflicto(vueloActual, otroVuelo, distanciaSeguridad))
                    {
                        return true;
                    }
                }
                k++;
            }
            return false;
        }
        // Función para buscar una velocidad segura para vuelo2 que evite el conflicto con vuelo1
        private double BuscarVelocidadSinConflicto(int indiceVuelo)
        {
            FlightPlan vuelo = listaVuelos.GetFlightPlan(indiceVuelo);
            double velOriginal = vuelo.GetVelocidad();

            // 1. Probamos reduciendo la velocidad de 5 en 5 (sin bajar de 10)
            double velPrueba = velOriginal - 5;
            while (velPrueba >= 10)
            {
                vuelo.SetVelocidad(velPrueba);
                if (!TieneConflictoConAlguno(indiceVuelo))
                {
                    vuelo.SetVelocidad(velOriginal); // Restauramos la original antes de devolver el resultado
                    return velPrueba;
                }
                velPrueba = velPrueba - 5;
            }

            // 2. Si reduciendo no se arregla, probamos aumentando de 5 en 5 (hasta un máximo razonable, ej. 500)
            velPrueba = velOriginal + 5;
            while (velPrueba <= 500)
            {
                vuelo.SetVelocidad(velPrueba);
                if (!TieneConflictoConAlguno(indiceVuelo))
                {
                    vuelo.SetVelocidad(velOriginal); // Restauramos la original
                    return velPrueba;
                }
                velPrueba = velPrueba + 5;
            }

            // Si ninguna velocidad lo evita, dejamos la original y devolvemos -1
            vuelo.SetVelocidad(velOriginal);
            return -1;
        }

        private bool cargandoVelocidad = false; //Interruptor de seguretat perquè el programa no es pensi que l'usuari ha canviat la velocitat quan només estem carregant dades
        private void cmbVuelos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cmbVuelos.SelectedIndex;
            if (index >= 0 && index < listaVuelos.DameNum())
            {
                FlightPlan vueloSeleccionado = listaVuelos.GetFlightPlan(index);
                cargandoVelocidad = true;
                numVelocidad.Value = (decimal)vueloSeleccionado.GetVelocidad();
                cargandoVelocidad = false;
            }
        }

        private void numVelocidad_ValueChanged(object sender, EventArgs e)
        {
            if (cargandoVelocidad) return; //si estem carregant la velocitat, no guardem un pas fals a l'historial
            int index = cmbVuelos.SelectedIndex;
            if (index >= 0 && index < listaVuelos.DameNum())
            {
                totalCambiosVelocidad++;
                GuardarEstadoActual();
                FlightPlan vueloSeleccionado = listaVuelos.GetFlightPlan(index);
                double velAnterior = vueloSeleccionado.GetVelocidad();
                double velNueva = (double)numVelocidad.Value;

                vueloSeleccionado.SetVelocidad(velNueva);
                listaCambios.Add(new VelocityChange(vueloSeleccionado.GetId(), vueloSeleccionado.GetCompany(), velAnterior, velNueva, "Cambio manual de velocidad"));

                ComprobarAlarmaConflicto();
                panelMap.Invalidate();
            }
        }
        private void GuardarEstadoActual()
        {
            historialEstados.Push(listaVuelos.Clonar());
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {
            //si estava en automàtic, parem el timer
            if (estado == 1)
            {
                timer1.Stop();
                estado = 0;
                auto.Text = "Automático";
            }
            if (historialEstados.Count > 0) //comprovem que hi ha algun estat anterior guardat a la pila
            {
                listaVuelos = historialEstados.Pop(); //recuperem tota la llista de l'últim estat guardat
                int i = 0;
                while (i < aviones.Count)
                {
                    aviones[i].Tag = listaVuelos.GetFlightPlan(i);
                    i++;
                }
                if (tiempoSimulado >= tiempoCiclo)
                {
                    tiempoSimulado -= tiempoCiclo;
                    ActualizarBarraTiempo();
                }

                //Actualitzem per si ha canviat la velocitat
                int index = cmbVuelos.SelectedIndex;
                if (index >= 0)
                {
                    cargandoVelocidad = true;
                    numVelocidad.Value = (decimal)listaVuelos.GetFlightPlan(index).GetVelocidad();
                    cargandoVelocidad = false;
                }
                ColocarAviones();
                ComprobarAlarmaConflicto();
                panelMap.Invalidate();
                panelMap.Update();
            }
            else
            {
                MessageBox.Show("No hi ha cap pas anterior per desfer."); //si la pila està buida avisem que no es pot tirar més enrere
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            timer1.Stop(); //parem la simulació mentre guardem
            estado = 0;
            auto.Text = "Automático";
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Ficheros de texto (*.txt)|*.txt";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                int resultado = listaVuelos.GuardarFichero(saveFileDialog.FileName);
                if (resultado == 0)
                {
                    MessageBox.Show("Fichero guardado correctamente.");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error al guardar el fichero.");
                }

            }
        }

        private void btnInformeCambios_Click(object sender, EventArgs e)
        {
            if (listaCambios.Count == 0)
            {
                MessageBox.Show("No se han realizado cambios de velocidad todavía.");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Ficheros de texto (*.txt)|*.txt";
            saveDialog.FileName = "Informe_Cambios_Velocidad.txt";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                BaseDeDades db = new BaseDeDades();
                db.Iniciar();

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(saveDialog.FileName))
                {
                    sw.WriteLine("INFORME DE CAMBIOS DE VELOCIDAD");
                    sw.WriteLine("Fecha de emisión: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));
                    sw.WriteLine("===============================");
                    sw.WriteLine();

                    int i = 0;
                    while (i < listaCambios.Count)
                    {
                        VelocityChange cambio = listaCambios[i];

                        string telefon = db.GetTelefon(cambio.Company);
                        string email = db.GetEmail(cambio.Company);

                        if (telefon == "") telefon = "No registrado en la base de datos";
                        if (email == "") email = "No registrado en la base de datos";

                        sw.WriteLine("[" + cambio.Hora + "] Vuelo: " + cambio.IdVuelo);
                        sw.WriteLine("Compañía: " + cambio.Company);
                        sw.WriteLine("Teléfono: " + telefon);
                        sw.WriteLine("Email: " + email);
                        sw.WriteLine("Cambio: Velocidad de " + cambio.VelocidadAnterior + " a " + cambio.VelocidadNueva);
                        sw.WriteLine("Motivo: " + cambio.Motivo);
                        sw.WriteLine("-------------------------------");

                        i++;
                    }
                }
                db.Cerrar();
                MessageBox.Show("Informe guardado correctamente.");
            }
        }

        private void ActualizarBarraTiempo()
        {
            int enVuelo = 0;
            int total = listaVuelos.DameNum();
            int i = 0;
            while (i < total)
            {
                if (!listaVuelos.GetFlightPlan(i).HasArrived())
                {
                    enVuelo++;
                }
                i++;
            }

            lblTiempoVuelos.Text = "⏱ Temps: " + tiempoSimulado + "s   |   ✈ En vol: " + enVuelo + "/" + total;
            

            // Quan tots els avions han arribat al destí (enVuelo == 0) i encara no hem ensenyat el resum
            if (total > 0 && enVuelo == 0 && !resumenMostrado)
            {
                resumenMostrado = true;
                timer1.Stop(); // Aturem el mode automàtic si estava en marxa
                auto.Text = "▶  Iniciar Automàtic";
                auto.BackColor = Color.SeaGreen;

                ResumenSimulacionForm ventanaResumen = new ResumenSimulacionForm(
                    tiempoSimulado,
                    total,
                    totalConflictosDetectados,
                    totalCambiosVelocidad
                );
                ventanaResumen.ShowDialog();
            }

        }


    }
}
 
