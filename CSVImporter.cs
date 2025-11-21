using System.IO;
using ControleAcessoLab.Model;
using ControleAcessoLab.DAO;

namespace ControleAcessoLab
{
    public class CSVImporter
    {
        public static void ImportarUsuarios(string caminho)
        {
            using (var reader = new StreamReader(caminho))
            {
                while (!reader.EndOfStream)
                {
                    var linha = reader.ReadLine();
                    var campos = linha.Split(',');

                    if (campos.Length == 4) //garantindo que todas as colunas estão no arquivo
                    {
                        Usuario u = new Usuario
                        {
                            Nome = campos[0].Trim(),
                            Login = campos[1].Trim(),
                            Senha = campos[2].Trim(),
                            Tipo = campos[3].Trim()
                        };
                        UsuarioDAO.Inserir(u);
                    }

                }

            }
        }
    }
}