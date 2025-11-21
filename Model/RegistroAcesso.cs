namespace ControleAcessoLab.Model
{
    public class RegistroAcesso
    {
        public int ID { get; set; }
        public int UsuarioID { get; set; }
        public int LaboratorioID { get; set; }
        public string DataHora { get; set; } //formato "yyyy-MM-dd HH:mm:ss"
        public string TipoAcesso { get; set; } //em=ntrada ou saída
    }
}
