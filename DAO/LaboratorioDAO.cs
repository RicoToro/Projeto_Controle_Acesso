using System.Collections.Generic;
using System.Data.SQLite;
using ControleAcessoLab.Model;

namespace ControleAcessoLab.DAO
{
    public class LaboratorioDAO
    {
        //INSERIR LABORATORIO
        public static void Inserir(Laboratorio lab)
        {
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "INSERT INTO Laboratorios (Nome, Local, Status) VALUES (@nome, @local, @status)";
            cmd.Parameters.AddWithValue("@nome", lab.Nome);
            cmd.Parameters.AddWithValue("@local", lab.Local);
            cmd.Parameters.AddWithValue("@status", lab.Status);
            cmd.ExecuteNonQuery();
        }
        //LISTANDO TODOS OS LABORATORIOS
        public static List<Laboratorio> Listar()
        {
            var lista = new List<Laboratorio>();
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "SELECT * FROM Laboratorios";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var l = new Laboratorio
                    {
                        ID = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Local = reader.GetString(2),
                        Status = reader.GetString(3),
                    };
                    lista.Add(l);
                }
            }
            return lista;
        }
    }
}
