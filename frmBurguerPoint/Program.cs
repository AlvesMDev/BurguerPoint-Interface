namespace frmBurguerPoint
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        //STAThread significa que o modelo de threading do aplicativo é baseado em um único thread de apartamento
        //(Single Threaded Apartment). Isso é necessário para aplicativos Windows Forms, pois eles dependem de componentes
        //COM que não são thread-safe. Ao marcar o método Main com [STAThread], você garante que o aplicativo seja executado
        //em um ambiente compatível com COM, permitindo a interação adequada com controles e componentes do Windows Forms.
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}