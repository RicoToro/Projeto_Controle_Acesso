using System.IO;
namespace ControleAcessoLab
{
    public class BackupManager
    {
        private static string caminhoBanco = "DataBase/controle_acesso.db";
        public static void FazerBackup(string destino)
        {
            File.Copy(caminhoBanco, destino, true);
        }
        public static void RestaurarBackup(string origem)
        {
            File.Copy(origem, caminhoBanco, true);
        }
    }
}