using ControleAcessoLab.DAO;
using ControleAcessoLab.Model;
using System;
using System.Windows.Forms;

namespace ControleAcessoLab
{
    public partial class FormRegistro : Form
    {
        public FormRegistro()
        {
            InitializeComponent();
            cmbTipoAcesso.Items.Add("entrada");
            cmbTipoAcesso.Items.Add("saída");
            cmbTipoAcesso.SelectedIndex = 0;
            //Preencher ComboBox dos Usuários
            cmbUsuario.DataSource = UsuarioDAO.Listar();
            cmbUsuario.DisplayMember = "Nome";
            cmbUsuario.ValueMember = "ID";
            //Preencher BomboBox de laboratório
            cmbLaboratorio.DataSource = LaboratorioDAO.Listar();
            cmbLaboratorio.DisplayMember = "Nome";
            cmbLaboratorio.ValueMember = "ID";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            RegistroAcesso r = new RegistroAcesso
            {
                UsuarioID = Convert.ToInt32(cmbUsuario.SelectedValue),
                LaboratorioID = Convert.ToInt32(cmbLaboratorio.SelectedValue),
                TipoAcesso = cmbTipoAcesso.SelectedItem.ToString(),
                DataHora = dtpDataHora.Value.ToString("yyyy-MM-dd HH:mm:ss")
            };
            RegistroAcessoDAO.Inserir(r);
            LogSistema log = new LogSistema
            {
                UsuarioID = 1,
                Tabela = "Usuarios",
                Acao = "Inserção",
                DataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            LogSistemaDAO.Inserir(log);
            MessageBox.Show("Acesso registrado!");
            dgvRegistros.DataSource = RegistroAcessoDAO.Listar();
            cmbTipoAcesso.SelectedIndex = 0;
            dtpDataHora.Value = DateTime.Now;
        }

        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvRegistros.DataSource = RegistroAcessoDAO.Listar();
            cmbTipoAcesso.SelectedIndex = 0;
            dtpDataHora.Value = DateTime.Now;
        }
    }
}
