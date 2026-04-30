using System;
using System.Data;
using System.Windows.Forms;

namespace TemakariaCRUD
{
    public partial class FormCadastro : Form
    {
        private readonly int _id;

        public FormCadastro(int id)
        {
            InitializeComponent();
            _id = id;
        }

        private void FormCadastro_Load(object sender, EventArgs e)
        {
            if (_id == 0)
            {
                this.Text = "Novo Registo";
                lblModo.Text = "Novo Registo";
            }
            else
            {
                this.Text = "Editar Registo";
                lblModo.Text = "Editar Registo";
                CarregarDados();
            }
        }

        private void CarregarDados()
        {
            try
            {
                DataRow row = DatabaseHelper.GetClienteById(_id);
                if (row == null)
                {
                    MessageBox.Show("Registo não encontrado.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                txtNome.Text = row["Nome"]?.ToString();
                mskTelefone.Text = row["Telefone"]?.ToString();
                txtEmail.Text = row["Email"]?.ToString();
                txtMorada.Text = row["Morada"]?.ToString();
                mskCodigoPostal.Text = row["CodigoPostal"]?.ToString();
                mskNIF.Text = row["NIF"]?.ToString();

                if (row["DataNasc"] != DBNull.Value)
                {
                    DateTime dt = Convert.ToDateTime(row["DataNasc"]);
                    mskDataNasc.Text = dt.ToString("dd/MM/yyyy");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;

            try
            {
                string nome = txtNome.Text.Trim();
                string telefone = mskTelefone.Text.Trim();
                string email = txtEmail.Text.Trim();
                string dataNasc = mskDataNasc.Text.Trim();
                string morada = txtMorada.Text.Trim();
                string codigoPostal = mskCodigoPostal.Text.Trim();
                string nif = mskNIF.Text.Replace(" ", "").Trim();

                if (_id == 0)
                    DatabaseHelper.InsertCliente(nome, telefone, email, dataNasc, morada, codigoPostal, nif);
                else
                    DatabaseHelper.UpdateCliente(_id, nome, telefone, email, dataNasc, morada, codigoPostal, nif);

                MessageBox.Show("Registo guardado com sucesso!", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar o registo:\n" + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private bool Validar()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O campo 'Nome' é obrigatório.", "Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return false;
            }

            string dataTxt = mskDataNasc.Text.Replace("/", "").Replace(" ", "");
            if (!string.IsNullOrEmpty(dataTxt) && dataTxt.Length > 0)
            {
                if (!DateTime.TryParseExact(mskDataNasc.Text, "dd/MM/yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out _))
                {
                    MessageBox.Show("A data de nascimento não é válida (formato: dd/mm/aaaa).",
                        "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    mskDataNasc.Focus();
                    return false;
                }
            }

            return true;
        }

        private void txtNome_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite apenas letras, espaços e backspace
            if (!char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void mskNIF_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite apenas dígitos e backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}
