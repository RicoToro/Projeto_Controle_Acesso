using System.Collections.Generic;
using System.Data.SQLite;
using ControleAcessoLab.Model;

namespace ControleAcessoLab.DAO
{
    public class UsuarioDAO
    {
        //INSERIR USUÁRIO
        public static void Inserir(Usuario usuario)
        {
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "INSERT INTO Usuarios (Nome, Login, Senha, Tipo) VALUES (@nome, @login, @senha, @tipo)";
            cmd.Parameters.AddWithValue("@nome", usuario.Nome);
            cmd.Parameters.AddWithValue("@login", usuario.Login);
            cmd.Parameters.AddWithValue("@senha", usuario.Senha);
            cmd.Parameters.AddWithValue("tipo", usuario.Tipo);
            cmd.ExecuteNonQuery();
        }
        //LISTANDO TODOS OS USUÁRIOS
        public static List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            var cmd = Conexao.Conectar().CreateCommand();
            cmd.CommandText = "SELECT * FROM Usuarios";
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var u = new Usuario
                    {
                        ID = reader.GetInt32(0),
                        Nome = reader.GetString(1),
                        Login = reader.GetString(2),
                        Senha = reader.GetString(3),
                        Tipo = reader.GetString(4)
                    };
                    lista.Add(u);
                }
            }
            return lista;
        }
    }
}
