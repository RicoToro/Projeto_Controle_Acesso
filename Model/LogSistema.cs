namespace ControleAcessoLab.Model
{
    public class LogSistema
    {
        public int ID { get; set; }
        public int UsuarioID { get; set; }
        public string Tabela { get; set; }
        public string Acao { get; set; }
        public string DataHora { get; set; }
    }
}