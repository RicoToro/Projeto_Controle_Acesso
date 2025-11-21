using System.Data.SQLite;
namespace ControleAcessoLab.DAO
{
    public class Conexao
    {
        private static SQLiteConnection conexao;

        public static SQLiteConnection Conectar()
        {
            //Declaração do caminho do arquivo .db
            string caminho = @"Data Source = Database\controle_acesso.db";

            conexao = new SQLiteConnection(caminho);
            conexao.Open();
            return conexao;
        }
    }
}

