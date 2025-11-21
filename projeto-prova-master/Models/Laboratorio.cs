using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using projeto_prova.Models;

namespace projeto_prova.Models
{
    /// <summary>
    /// Intuito de funcionar como histórico dos acessos de entrada e saída dos laboratórios
    /// Controle de laboratórios disponíveis
    /// Geração de relatórios aqui (através dos logs)
    /// Cadastro de novos laboratórios (?)
    /// </summary>
    internal class Laboratorio
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;  /// evitar valores nulos
        public string Local { get; set; } = string.Empty;
        public int Capacidade { get; set; }
        public bool Disponivel { get; set; }
        public List <logAcesso> acessoLog { get; set; } = new();

        public class logAcesso /// um laboratorio pode ter diversos logs (nivel de acessos)
        {
            public int Id { get; set; } /// identificador para o banco
            public DateTime dataHora { get; set; }
            public string Acao { get; set; } = string.Empty; /// entrada~saída de um laboratório
            public Usuario Usuario { get; set; } = null!; /// NÃO SERÁ NULA, começará nulo e será preenchido depois / saber quem acessou
            public Laboratorio Laboratorio { get; set; } = null!; /// qual lab foi acessado.
        }
    }
}
