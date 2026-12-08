using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class VelocityChange
    {
            public string IdVuelo;
            public string Company;
            public double VelocidadAnterior;
            public double VelocidadNueva;
            public string Motivo; // "Recomendació inicial per resoldre conflicte" o "Canvi manual"
        public string Hora;

            public VelocityChange(string idVuelo, string company, double velAnt, double velNueva, string motivo)
            {
                this.IdVuelo = idVuelo;
                this.Company = company;
                this.VelocidadAnterior = velAnt;
                this.VelocidadNueva = velNueva;
                this.Motivo = motivo;
                this.Hora = DateTime.Now.ToString("HH:mm:ss");
        }
        
    }
}
