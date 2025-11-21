
using System;
using ControleAcessoLab.DAO;
using System.Windows.Forms;
using ControleAcessoLab.Model;
using System.Security.Cryptography.X509Certificates;

namespace ControleAcessoLab
{
    public partial class FormUsuario : Form
    {
        public FormUsuario()
        {
            InitializeComponent(); // fundamental
            cmbTipo.Items.Add("admin");
            cmbTipo.Items.Add("comum");
            cmbTipo.SelectedIndex = 0;
            
            
        }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            Usuario u = new Usuario
            {
                Nome = txtNome.Text,
                Login = txtLogin.Text,
                Senha = txtSenha.Text,
                Tipo = cmbTipo.SelectedItem.ToString()
            };

            UsuarioDAO.Inserir(u);
            LogSistema log = new LogSistema
            {
                UsuarioID = 1,
                Tabela = "Usuarios",
                Acao = "Inserção",
                DataHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            LogSistemaDAO.Inserir(log);
            MessageBox.Show("Usuário cadastrado!");
            dgvUsuarios.DataSource = UsuarioDAO.Listar();
            txtNome.Clear();
            txtLogin.Clear();
            txtSenha.Clear();
            cmbTipo.SelectedIndex = 0;
        }
        private void btnListar_Click(Object sender, EventArgs e)
        {
            dgvUsuarios.DataSource = UsuarioDAO.Listar();
        }

        private void btnImportarCSV_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Arquivo CSV (*.csv)|*csv";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CSVImporter.ImportarUsuarios(ofd.FileName);
                MessageBox.Show("Importação concluída com sucesso!");
                dgvUsuarios.DataSource = UsuarioDAO.Listar();
            }
        }
    }
}
