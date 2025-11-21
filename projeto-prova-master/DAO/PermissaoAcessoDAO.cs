using System.Collections.Generic;
using System.Data.SQLite;
using ControleAcessoLab.Model;

namespace ControleAcessoLab.DAO
{
    public class PermissaoAcessoDAO
    {
        //INSERIR ACESSOS
        public static void Inserir(PermissaoAcesso pa)
        {
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "INSERT INTO PermissoesAcesso (UsuarioID, LaboratorioID) VALUES (@usuario, @lab)";
            cmd.Parameters.AddWithValue("@usuario", pa.UsuarioID);
            cmd.Parameters.AddWithValue("@lab", pa.LaboratorioID);
            cmd.ExecuteNonQuery();
        }
        //LISTANDO TODOS OS ACESSOS
        public static List<PermissaoAcesso> Listar()
        {
            var lista = new List<PermissaoAcesso>();
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "SELECT * FROM PermissoesAcesso";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var perm = new PermissaoAcesso
                    {
                        ID = reader.GetInt32(0),
                        UsuarioID = reader.GetInt32(1),
                        LaboratorioID = reader.GetInt32(2),
                    };
                    lista.Add(perm);
                }
            }
            return lista;
        }
    }
}
