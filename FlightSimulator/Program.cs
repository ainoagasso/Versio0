namespace FlightSimulator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Registre formRegistre = new Registre();
            if (formRegistre.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MenuForm(formRegistre.UsuarioLogueado));
            }
            
        }
    }
}