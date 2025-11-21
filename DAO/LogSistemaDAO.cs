using System.Collections.Generic;
using System.Data.SQLite;
using ControleAcessoLab.Model;

namespace ControleAcessoLab.DAO
{
    public class LogSistemaDAO
    {
        //INSERIR REGISTROS
        public static void Inserir(LogSistema log)
        {
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "INSERT INTO LogsSistema (UsuarioID, Tabela, Acao, DataHora) VALUES (@usuario, @tabela, @acao, @data)";
            cmd.Parameters.AddWithValue("@usuario", log.UsuarioID);
            cmd.Parameters.AddWithValue("@tabela", log.Tabela);
            cmd.Parameters.AddWithValue("@acao", log.Acao);
            cmd.Parameters.AddWithValue("@data", log.DataHora);
            cmd.ExecuteNonQuery();
        }
        //LISTANDO TODOS OS LOGS
        public static List<LogSistema> Listar()
        {
            var lista = new List<LogSistema>();
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "SELECT * FROM LogsSistema";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var logs = new LogSistema
                    {
                        ID = reader.GetInt32(reader.GetOrdinal("ID")),
                        UsuarioID = reader.GetInt32(reader.GetOrdinal("UsuarioID")),
                        Tabela = reader.GetString(reader.GetOrdinal("Tabela")),
                        Acao = reader.GetString(reader.GetOrdinal("Acao")),
                        DataHora = reader[reader.GetOrdinal("DataHora")].ToString()
                    };
                    lista.Add(logs);
                }
            }
            return lista;
        }
    }
}