using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class BaseDeDades
    {
        private SQLiteConnection cnx; //"connexió"

        public void Iniciar()
        {
            string dataSource = "Data Source=usuaris.db"; //arxiu on es guardaran les dades
            cnx = new SQLiteConnection(dataSource); //connectem amb l'arxiu
            cnx.Open(); //obrim connexió

            // PRIMARY KEY és la clau primària, no pot haver-hi dos usuaris amb el mateix nom
            string sqlTabla = "CREATE TABLE IF NOT EXISTS usuaris (username varchar PRIMARY KEY, contrasenya VARCHAR);";
            SQLiteCommand cmd = new SQLiteCommand(sqlTabla, cnx);
            int rows = cmd.ExecuteNonQuery();

            string sqlCompanyies = "CREATE TABLE IF NOT EXISTS companyies (nom VARCHAR PRIMARY KEY, telefon VARCHAR, email VARCHAR);";
            SQLiteCommand cmd2 = new SQLiteCommand(sqlCompanyies, cnx);
            cmd2.ExecuteNonQuery();

        }

        public int IniciSessio(string username, string contrasenya)
        {

            DataTable dt = new DataTable(); //creem una taula temporal per guardar el resultat
            string sqlselect = "SELECT * FROM usuaris WHERE username = '" + username + "'"; //busquem si ja existeix un usuari amb aquest nom el "'" del final només pq es string
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sqlselect, cnx);
            int rows1 = adp.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                string password = Convert.ToString(dt.Rows[0]["contrasenya"]); //agafem la contrasenya per mirar si coincideix
                if (password == contrasenya)
                    return 1;
                else
                    return 2;
            }
            else //si no hem trobat cap fila, es usuari nou
            {
                string sqlinsert = "INSERT INTO usuaris VALUES ('" + username + "', '" + contrasenya + "')";
                SQLiteCommand command = new SQLiteCommand(sqlinsert, cnx);
                int rows2 = command.ExecuteNonQuery();
                return 0;
            }

        }
        public int InsertarCompania(string nom, string telefon, string email)
        {
            try
            {
                string sql = "INSERT INTO companyies (nom, telefon, email) VALUES ('" + nom + "', '" + telefon + "', '" + email + "')";
                SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
                cmd.ExecuteNonQuery();
                return 0;
            }
            catch (SQLiteException ex)
            {
                if (ex.ResultCode == SQLiteErrorCode.Constraint)
                {
                    return 1;
                }
                return -1;
            }
            catch (InvalidOperationException)
            {
                return -1;
            }
        }
        public int EliminarCompania(string nom)
        {
            try
            {
                string sql = "DELETE FROM companyies WHERE nom = '" + nom + "'";
                SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
                int files = cmd.ExecuteNonQuery();
                if (files == 0)
                {
                    return 1;
                }
                return 0;
            }
            catch (SQLiteException)
            {
                return -1;
            }
            catch (InvalidOperationException)
            {
                return -1;
            }
        }
        public DataTable GetCompanyies()
        {
            DataTable dt = new DataTable();
            SQLiteDataAdapter adp = new SQLiteDataAdapter("SELECT nom, telefon, email FROM companyies ORDER BY nom", cnx);
            adp.Fill(dt);
            return dt;
        }
        public string GetTelefon(string nom)
        {
            string sql = "SELECT telefon FROM companyies WHERE nom = '" + nom + "'";
            SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
            object r = cmd.ExecuteScalar();
            if (r == null)
            {
                return "No està en la base de dades";
            }
            return Convert.ToString(r);
        }
        public string GetEmail(string nom)
        {
            string sql = "SELECT email FROM companyies WHERE nom = '" + nom + "'";
            SQLiteCommand cmd = new SQLiteCommand(sql, cnx);
            object r = cmd.ExecuteScalar();
            if (r == null)
            {
                return "No està en la base de dades";
            }
            return Convert.ToString(r);
        }

        public void Cerrar()
        {
            cnx.Close();
        }
    }
}


