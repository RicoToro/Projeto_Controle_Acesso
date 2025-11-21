using ControleAcessoLab.DAO;
using ControleAcessoLab.Model;
using System;
using System.Windows.Forms;

namespace ControleAcessoLab
{
    public partial class FormPermissao : Form
    {
        public FormPermissao()
        {
            InitializeComponent();
            //Preencher usuários
            cmbUsuario.DataSource = UsuarioDAO.Listar();
            cmbUsuario.DisplayMember = "Nome";
            cmbUsuario.ValueMember = "ID";
            //Preencher laboratórios
            cmbLaboratorio.DataSource = LaboratorioDAO.Listar();
            cmbLaboratorio.DisplayMember = "Nome";
            cmbLaboratorio.ValueMember = "ID";
        }

        private void btnPermitir_Click(object sender, EventArgs e)
        {
            PermissaoAcesso p = new PermissaoAcesso
            {
                UsuarioID = Convert.ToInt32(cmbUsuario.SelectedValue)
            };
            PermissaoAcessoDAO.Inserir(p);
            LogSistema log = new LogSistema
            {
                UsuarioID = 1,
                Tabela = "Usuarios",
                Acao = "Inserção",
                DataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            LogSistemaDAO.Inserir(log);
            MessageBox.Show("Permissão cadastrada!");

            dgvPermissoes.DataSource = PermissaoAcessoDAO.Listar();
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvPermissoes.DataSource = PermissaoAcessoDAO.Listar();
        }
    }
}
