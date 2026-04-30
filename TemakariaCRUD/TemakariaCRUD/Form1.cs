using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace TemakariaCRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void CarregarDados()
        {
            try
            {
                dgvClientes.DataSource = DatabaseHelper.GetAllClientes();
                FormatarGrelha();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao ligar à base de dados.\n\n" +
                    "Verifique a string de ligação em App.config.\n\n" + ex.Message,
                    "Erro de Ligação", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatarGrelha()
        {
            if (dgvClientes.Columns.Count == 0) return;

            dgvClientes.Columns["ID"].HeaderText = "ID";
            dgvClientes.Columns["ID"].Width = 45;
            dgvClientes.Columns["Nome"].HeaderText = "Nome";
            dgvClientes.Columns["Telefone"].HeaderText = "Telefone";
            dgvClientes.Columns["Email"].HeaderText = "Email";
            dgvClientes.Columns["DataNasc"].HeaderText = "Dt. Nasc.";
            dgvClientes.Columns["DataNasc"].Width = 80;
            dgvClientes.Columns["Morada"].HeaderText = "Morada";
            dgvClientes.Columns["CodigoPostal"].HeaderText = "Cód. Postal";
            dgvClientes.Columns["CodigoPostal"].Width = 90;
            dgvClientes.Columns["NIF"].HeaderText = "NIF";
            dgvClientes.Columns["NIF"].Width = 90;

            dgvClientes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(139, 0, 0);
            dgvClientes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvClientes.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvClientes.EnableHeadersVisualStyles = false;

            dgvClientes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
            dgvClientes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(200, 0, 0);
            dgvClientes.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            using (var form = new FormCadastro(0))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    CarregarDados();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registo para editar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
            using (var form = new FormCadastro(id))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    CarregarDados();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecione um registo para eliminar.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nome = dgvClientes.SelectedRows[0].Cells["Nome"].Value?.ToString();
            var confirm = MessageBox.Show(
                $"Tem a certeza que deseja eliminar o registo de '{nome}'?",
                "Confirmar Eliminação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                int id = Convert.ToInt32(dgvClientes.SelectedRows[0].Cells["ID"].Value);
                DatabaseHelper.DeleteCliente(id);
                CarregarDados();
                MessageBox.Show("Registo eliminado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao eliminar o registo:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            string termo = txtPesquisar.Text.Trim();
            if (string.IsNullOrEmpty(termo))
            {
                CarregarDados();
                return;
            }

            try
            {
                dgvClientes.DataSource = DatabaseHelper.SearchClientes(termo);
                FormatarGrelha();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro na pesquisa:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtPesquisar.Clear();
            CarregarDados();
        }

        private void txtPesquisar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnPesquisar_Click(sender, e);
        }
    }
}
