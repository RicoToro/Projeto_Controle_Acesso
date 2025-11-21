using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
using static projeto_prova.Models.Laboratorio;

namespace projeto_prova.Models
{
    internal class Usuario
    {
        /// <summary>
        /// Declaração de variáveis 
        /// A ideia neste trecho é criar uma classe Usuário cuja senha é criptografada pelo programa para garantir a integridade do usuário.
        /// </summary>
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Senha { get; set; }
        public string senhaHash { get; set; } = String.Empty;
        public NivelAcesso Nivel { get; set; }

        public static string geraHash(string senha)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(senha);
            byte[] hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        public void defineSenha(string senhaTexto)
        {
            senhaHash = geraHash(senhaTexto);
        }

        public bool verificaSenha(string senhaDigitada)
        {
            return senhaHash == geraHash(senhaDigitada);
        }
        public enum NivelAcesso
        {
            admin,
            user
        }
        public List<logAcesso> acessoLog { get; set; } = new();


    }
}
