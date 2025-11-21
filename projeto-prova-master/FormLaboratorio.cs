using System;
using System.Windows.Forms;
using ControleAcessoLab.DAO;
using ControleAcessoLab.Model;

namespace ControleAcessoLab
{
    public partial class FormLaboratorio : Form
    {
        public FormLaboratorio()
        {
            InitializeComponent();
            cmbStatus.Items.Add("ativo");
            cmbStatus.Items.Add("manutenção");
            cmbStatus.Items.Add("inativo");
            cmbStatus.SelectedIndex = 0;
        }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtLocal.Text))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }
            Laboratorio lab = new Laboratorio
            {
                Nome = txtNome.Text,
                Local = txtLocal.Text,
                Status = cmbStatus.SelectedItem.ToString()
            };
            LaboratorioDAO.Inserir(lab);
            LogSistema log = new LogSistema
            {
                UsuarioID = 1,
                Tabela = "Usuarios",
                Acao = "Inserção",
                DataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            LogSistemaDAO.Inserir(log);
            MessageBox.Show("Laboratório cadastrado com sucesso!");
            dgvLaboratorios.DataSource = LaboratorioDAO.Listar();
            txtNome.Clear();
            txtLocal.Clear();
            cmbStatus.SelectedIndex = 0;
        }
        private void btnListar_Click(object sender, EventArgs e)
        {
            dgvLaboratorios.DataSource = LaboratorioDAO.Listar();
        }
    }
}
