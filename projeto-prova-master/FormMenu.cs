using System;
using System.Windows.Forms;

namespace ControleAcessoLab
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void btnUsuario_Click(object sender, EventArgs e)
        {
            FormUsuario f =new FormUsuario();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void btnLaboratorio_Click(object sender, EventArgs e)
        {
            FormLaboratorio f =new FormLaboratorio();
            f.MdiParent = this;
            f.Show();
        }

        private void btnRegistro_Click(object sender, EventArgs e)
        {
            FormRegistro f =new FormRegistro();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void btnPermissao_Click(object sender, EventArgs e)
        {
            FormPermissao f =new FormPermissao();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void btnLogs_Click(object sender, EventArgs e)
        {
            FormLog f =new FormLog();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            FormBackup f =new FormBackup();
            f.MdiParent = this;
            f.WindowState = FormWindowState.Maximized;
            f.Show();
        }
    }
}
