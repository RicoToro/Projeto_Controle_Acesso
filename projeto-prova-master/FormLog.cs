using ControleAcessoLab.DAO;
using System;
using System.Windows.Forms;

namespace ControleAcessoLab
{
    public partial class FormLog : Form
    {
        public FormLog()
        {
            InitializeComponent();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvLogs.DataSource = LogSistemaDAO.Listar();
        }
    }
}
