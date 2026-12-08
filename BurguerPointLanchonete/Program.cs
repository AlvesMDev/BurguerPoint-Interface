using System;
using System.Windows.Forms;

namespace BurguerPointLanchonete
{
    internal static class Program
    {
        [STAThread]
        /*
         STA é um modelo de comunicação da tecnologia COM do Windows.
        Ele organiza como determinados componentes recebem chamadas.
        O atributo [STAThread] configura a thread principal da aplicação para usar esse modelo.
         */
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using var conexao =
                    BackBurguerPoint.Repository.Banco.CriarConexao();

                conexao.Open();

                MessageBox.Show("Conexão com o banco realizada!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar: " + ex.Message);
            }

            Application.Run(new Form1());
        }
    }
}
