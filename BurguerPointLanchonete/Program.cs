using System;
using System.Windows.Forms;

namespace BurguerPointLanchonete
{
    internal static class Program
    {
      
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
