namespace TemakariaCRUD
{
    partial class FormCadastro
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // --- Painel esquerdo (imagem / decorativo) ---
            this.panelLeft = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblNomeRestaurante = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblModo = new System.Windows.Forms.Label();

            // --- Painel direito (campos do formulário) ---
            this.panelRight = new System.Windows.Forms.Panel();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblTelefone = new System.Windows.Forms.Label();
            this.mskTelefone = new System.Windows.Forms.MaskedTextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblDataNasc = new System.Windows.Forms.Label();
            this.mskDataNasc = new System.Windows.Forms.MaskedTextBox();
            this.lblMorada = new System.Windows.Forms.Label();
            this.txtMorada = new System.Windows.Forms.TextBox();
            this.lblCodigoPostal = new System.Windows.Forms.Label();
            this.mskCodigoPostal = new System.Windows.Forms.MaskedTextBox();
            this.lblNIF = new System.Windows.Forms.Label();
            this.mskNIF = new System.Windows.Forms.MaskedTextBox();

            // --- Painel inferior (botões) ---
            this.panelBottom = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.panelRight.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();

            // ====================================================
            // panelLeft  (220 px de largura, cor vinho)
            // ====================================================
            this.panelLeft.BackColor = System.Drawing.Color.FromArgb(139, 0, 0);
            this.panelLeft.Controls.Add(this.picLogo);
            this.panelLeft.Controls.Add(this.lblNomeRestaurante);
            this.panelLeft.Controls.Add(this.lblSubtitulo);
            this.panelLeft.Controls.Add(this.lblModo);
            this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLeft.Location = new System.Drawing.Point(0, 0);
            this.panelLeft.Name = "panelLeft";
            this.panelLeft.Size = new System.Drawing.Size(200, 530);
            this.panelLeft.TabIndex = 0;

            // picLogo  (coloque uma imagem em: imagens\logo.png)
            this.picLogo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picLogo.Location = new System.Drawing.Point(25, 30);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(150, 150);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(120, 0, 0);

            // lblNomeRestaurante
            this.lblNomeRestaurante.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblNomeRestaurante.ForeColor = System.Drawing.Color.White;
            this.lblNomeRestaurante.Location = new System.Drawing.Point(10, 200);
            this.lblNomeRestaurante.Name = "lblNomeRestaurante";
            this.lblNomeRestaurante.Size = new System.Drawing.Size(180, 36);
            this.lblNomeRestaurante.TabIndex = 1;
            this.lblNomeRestaurante.Text = "Temakaria";
            this.lblNomeRestaurante.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblSubtitulo
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(255, 200, 200);
            this.lblSubtitulo.Location = new System.Drawing.Point(10, 238);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(180, 20);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Gestao de Clientes";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblModo  (texto dinâmico: "Novo Registo" ou "Editar Registo")
            this.lblModo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblModo.ForeColor = System.Drawing.Color.White;
            this.lblModo.Location = new System.Drawing.Point(10, 420);
            this.lblModo.Name = "lblModo";
            this.lblModo.Size = new System.Drawing.Size(180, 28);
            this.lblModo.TabIndex = 3;
            this.lblModo.Text = "Novo Registo";
            this.lblModo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // ====================================================
            // panelRight  (área principal com os campos)
            // ====================================================
            this.panelRight.BackColor = System.Drawing.Color.White;
            this.panelRight.Controls.Add(this.lblNome);
            this.panelRight.Controls.Add(this.txtNome);
            this.panelRight.Controls.Add(this.lblTelefone);
            this.panelRight.Controls.Add(this.mskTelefone);
            this.panelRight.Controls.Add(this.lblEmail);
            this.panelRight.Controls.Add(this.txtEmail);
            this.panelRight.Controls.Add(this.lblDataNasc);
            this.panelRight.Controls.Add(this.mskDataNasc);
            this.panelRight.Controls.Add(this.lblMorada);
            this.panelRight.Controls.Add(this.txtMorada);
            this.panelRight.Controls.Add(this.lblCodigoPostal);
            this.panelRight.Controls.Add(this.mskCodigoPostal);
            this.panelRight.Controls.Add(this.lblNIF);
            this.panelRight.Controls.Add(this.mskNIF);
            this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRight.Location = new System.Drawing.Point(200, 0);
            this.panelRight.Name = "panelRight";
            this.panelRight.Padding = new System.Windows.Forms.Padding(20, 15, 15, 0);
            this.panelRight.Size = new System.Drawing.Size(310, 530);
            this.panelRight.TabIndex = 1;

            // --- Nome ---
            this.lblNome.AutoSize = true;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNome.Location = new System.Drawing.Point(20, 20);
            this.lblNome.Name = "lblNome";
            this.lblNome.Text = "Nome Completo *";

            this.txtNome.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNome.Location = new System.Drawing.Point(20, 40);
            this.txtNome.MaxLength = 100;
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(265, 26);
            this.txtNome.TabIndex = 0;
            this.txtNome.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNome_KeyPress);

            // --- Telefone ---
            this.lblTelefone.AutoSize = true;
            this.lblTelefone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTelefone.Location = new System.Drawing.Point(20, 82);
            this.lblTelefone.Name = "lblTelefone";
            this.lblTelefone.Text = "Telefone";

            this.mskTelefone.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskTelefone.Location = new System.Drawing.Point(20, 102);
            this.mskTelefone.Mask = "999 999 999";
            this.mskTelefone.Name = "mskTelefone";
            this.mskTelefone.Size = new System.Drawing.Size(140, 26);
            this.mskTelefone.TabIndex = 1;
            this.mskTelefone.PromptChar = '_';

            // --- Email ---
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.Location = new System.Drawing.Point(20, 144);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email";

            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.Location = new System.Drawing.Point(20, 164);
            this.txtEmail.MaxLength = 100;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(265, 26);
            this.txtEmail.TabIndex = 2;

            // --- Data de Nascimento ---
            this.lblDataNasc.AutoSize = true;
            this.lblDataNasc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDataNasc.Location = new System.Drawing.Point(20, 206);
            this.lblDataNasc.Name = "lblDataNasc";
            this.lblDataNasc.Text = "Data de Nascimento";

            this.mskDataNasc.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskDataNasc.Location = new System.Drawing.Point(20, 226);
            this.mskDataNasc.Mask = "99/99/9999";
            this.mskDataNasc.Name = "mskDataNasc";
            this.mskDataNasc.Size = new System.Drawing.Size(120, 26);
            this.mskDataNasc.TabIndex = 3;
            this.mskDataNasc.PromptChar = '_';

            // --- Morada ---
            this.lblMorada.AutoSize = true;
            this.lblMorada.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblMorada.Location = new System.Drawing.Point(20, 268);
            this.lblMorada.Name = "lblMorada";
            this.lblMorada.Text = "Morada";

            this.txtMorada.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMorada.Location = new System.Drawing.Point(20, 288);
            this.txtMorada.MaxLength = 200;
            this.txtMorada.Name = "txtMorada";
            this.txtMorada.Size = new System.Drawing.Size(265, 26);
            this.txtMorada.TabIndex = 4;

            // --- Código Postal ---
            this.lblCodigoPostal.AutoSize = true;
            this.lblCodigoPostal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCodigoPostal.Location = new System.Drawing.Point(20, 330);
            this.lblCodigoPostal.Name = "lblCodigoPostal";
            this.lblCodigoPostal.Text = "Código Postal";

            this.mskCodigoPostal.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskCodigoPostal.Location = new System.Drawing.Point(20, 350);
            this.mskCodigoPostal.Mask = "9999-999";
            this.mskCodigoPostal.Name = "mskCodigoPostal";
            this.mskCodigoPostal.Size = new System.Drawing.Size(110, 26);
            this.mskCodigoPostal.TabIndex = 5;
            this.mskCodigoPostal.PromptChar = '_';

            // --- NIF ---
            this.lblNIF.AutoSize = true;
            this.lblNIF.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNIF.Location = new System.Drawing.Point(20, 392);
            this.lblNIF.Name = "lblNIF";
            this.lblNIF.Text = "NIF";

            this.mskNIF.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.mskNIF.Location = new System.Drawing.Point(20, 412);
            this.mskNIF.Mask = "999 999 999";
            this.mskNIF.Name = "mskNIF";
            this.mskNIF.Size = new System.Drawing.Size(130, 26);
            this.mskNIF.TabIndex = 6;
            this.mskNIF.PromptChar = '_';
            this.mskNIF.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.mskNIF_KeyPress);

            // ====================================================
            // panelBottom  (botões Guardar / Cancelar)
            // ====================================================
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.panelBottom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBottom.Controls.Add(this.btnGuardar);
            this.panelBottom.Controls.Add(this.btnCancelar);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 480);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(510, 50);
            this.panelBottom.TabIndex = 2;

            // btnGuardar
            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(0, 128, 0);
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(220, 8);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(120, 33);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            // btnCancelar
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(150, 150, 150);
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(355, 8);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(120, 33);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // ====================================================
            // FormCadastro
            // ====================================================
            this.AcceptButton = this.btnGuardar;
            this.CancelButton = this.btnCancelar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(510, 530);
            this.Controls.Add(this.panelRight);
            this.Controls.Add(this.panelLeft);
            this.Controls.Add(this.panelBottom);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCadastro";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Registo de Cliente";
            this.Load += new System.EventHandler(this.FormCadastro_Load);
            this.panelLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.panelRight.ResumeLayout(false);
            this.panelRight.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // --- Painel esquerdo ---
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblNomeRestaurante;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblModo;

        // --- Painel direito ---
        private System.Windows.Forms.Panel panelRight;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblTelefone;
        private System.Windows.Forms.MaskedTextBox mskTelefone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblDataNasc;
        private System.Windows.Forms.MaskedTextBox mskDataNasc;
        private System.Windows.Forms.Label lblMorada;
        private System.Windows.Forms.TextBox txtMorada;
        private System.Windows.Forms.Label lblCodigoPostal;
        private System.Windows.Forms.MaskedTextBox mskCodigoPostal;
        private System.Windows.Forms.Label lblNIF;
        private System.Windows.Forms.MaskedTextBox mskNIF;

        // --- Painel inferior ---
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
