using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ControleAcessoLab
{
    public partial class FormBackup : Form
    {
        public FormBackup()
        {
            InitializeComponent();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Banco de Dados (*.db)|*.db";
            sfd.FileName = "backup_controle_acesso.db";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                BackupManager.FazerBackup(sfd.FileName);
                MessageBox.Show("Backup realizado com sucesso!");
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Banco de Dados (*.db)|*.db";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                BackupManager.RestaurarBackup(ofd.FileName);
                MessageBox.Show("Backup restaurado! Reinicie o sistema para atualizar as alterações");
            }
        }
    }
}
