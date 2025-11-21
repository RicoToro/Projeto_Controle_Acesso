using System.Collections.Generic;
using System.Data.SQLite;
using ControleAcessoLab.Model;

namespace ControleAcessoLab.DAO
{
    public class RegistroAcessoDAO
    {
        //INSERIR REGISTROS
        public static void Inserir(RegistroAcesso r)
        {
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "INSERT INTO RegistrosAcesso (UsuarioID, LaboratorioID, DataHora, TipoAcesso) VALUES (@usuario, @lab, @data, @tipo)";
            cmd.Parameters.AddWithValue("@usuario", r.UsuarioID);
            cmd.Parameters.AddWithValue("@lab", r.LaboratorioID);
            cmd.Parameters.AddWithValue("@data", r.DataHora);
            cmd.Parameters.AddWithValue("@tipo", r.TipoAcesso);
            cmd.ExecuteNonQuery();
        }
        //LISTANDO TODOS OS REGISTROS
        public static List<RegistroAcesso> Listar()
        {
            var lista = new List<RegistroAcesso>();
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "SELECT * FROM RegistrosAcesso";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var reg = new RegistroAcesso
                    {
                        ID = reader.GetInt32(0),
                        UsuarioID = reader.GetInt32(1),
                        LaboratorioID = reader.GetInt32(2),
                        DataHora = reader.GetString(3),
                        TipoAcesso = reader.GetString(4),
                    };
                    lista.Add(reg);
                }
            }
            return lista;
        }
    }
}
