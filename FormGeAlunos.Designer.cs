namespace Gestao_de_aluno_ZJ
{
    partial class FormGeAlunos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGeAlunos));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            btnPesquisar = new Button();
            pictureBox1 = new PictureBox();
            txtPesquisarAluno = new TextBox();
            label1 = new Label();
            btnConsultarDados = new Button();
            btnEditarDados = new Button();
            btnEliminarAluno = new Button();
            btnCadastrarAluno = new Button();
            dgvAlunos = new DataGridView();
            colRegisto = new DataGridViewTextBoxColumn();
            colNome = new DataGridViewTextBoxColumn();
            colGenero = new DataGridViewTextBoxColumn();
            colClasse = new DataGridViewTextBoxColumn();
            colTurma = new DataGridViewTextBoxColumn();
            colCurso = new DataGridViewTextBoxColumn();
            grpDadosAluno = new GroupBox();
            txtDadosTelefone = new TextBox();
            txtDadosNascimento = new TextBox();
            txtDadosCurso = new TextBox();
            txtDadosTurma = new TextBox();
            txtDadosGenero = new TextBox();
            txtDadosClasse = new TextBox();
            txtDadosNome = new TextBox();
            txtDadosRegisto = new TextBox();
            lblDadosTelefone = new Label();
            lblDadosNascimento = new Label();
            lblDadosCurso = new Label();
            lblDadosGenero = new Label();
            lblDadosTurma = new Label();
            lblDadosNome = new Label();
            lblDadosClasse = new Label();
            lblDadosRegisto = new Label();
            picFotoAluno = new PictureBox();
            btnsair = new Button();
            btnvoltar = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).BeginInit();
            grpDadosAluno.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picFotoAluno).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(btnPesquisar);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(txtPesquisarAluno);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(12, 9);
            panel1.Name = "panel1";
            panel1.Size = new Size(803, 54);
            panel1.TabIndex = 0;
            // 
            // btnPesquisar
            // 
            btnPesquisar.BackColor = Color.Blue;
            btnPesquisar.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPesquisar.ForeColor = Color.White;
            btnPesquisar.Image = (Image)resources.GetObject("btnPesquisar.Image");
            btnPesquisar.ImageAlign = ContentAlignment.MiddleLeft;
            btnPesquisar.Location = new Point(636, 11);
            btnPesquisar.Name = "btnPesquisar";
            btnPesquisar.Size = new Size(164, 35);
            btnPesquisar.TabIndex = 3;
            btnPesquisar.Text = "Pesquisar";
            btnPesquisar.TextAlign = ContentAlignment.MiddleRight;
            btnPesquisar.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.ErrorImage = (Image)resources.GetObject("pictureBox1.ErrorImage");
            pictureBox1.Image = Properties.Resources._3917061;
            pictureBox1.Location = new Point(13, 11);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(35, 33);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // txtPesquisarAluno
            // 
            txtPesquisarAluno.Location = new Point(161, 13);
            txtPesquisarAluno.Multiline = true;
            txtPesquisarAluno.Name = "txtPesquisarAluno";
            txtPesquisarAluno.Size = new Size(464, 33);
            txtPesquisarAluno.TabIndex = 1;
            txtPesquisarAluno.Text = "Digite o nome, número de Registo ou turma...";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(53, 19);
            label1.Name = "label1";
            label1.Size = new Size(118, 27);
            label1.TabIndex = 0;
            label1.Text = "Pesquisar Aluno";
            // 
            // btnConsultarDados
            // 
            btnConsultarDados.BackColor = Color.Blue;
            btnConsultarDados.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConsultarDados.ForeColor = Color.White;
            btnConsultarDados.Image = (Image)resources.GetObject("btnConsultarDados.Image");
            btnConsultarDados.ImageAlign = ContentAlignment.MiddleLeft;
            btnConsultarDados.Location = new Point(12, 69);
            btnConsultarDados.Name = "btnConsultarDados";
            btnConsultarDados.Size = new Size(179, 42);
            btnConsultarDados.TabIndex = 3;
            btnConsultarDados.Text = "Consultar Dados";
            btnConsultarDados.TextAlign = ContentAlignment.MiddleRight;
            btnConsultarDados.UseVisualStyleBackColor = false;
            // 
            // btnEditarDados
            // 
            btnEditarDados.BackColor = Color.Green;
            btnEditarDados.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditarDados.ForeColor = Color.White;
            btnEditarDados.Image = (Image)resources.GetObject("btnEditarDados.Image");
            btnEditarDados.ImageAlign = ContentAlignment.MiddleLeft;
            btnEditarDados.Location = new Point(217, 69);
            btnEditarDados.Name = "btnEditarDados";
            btnEditarDados.Size = new Size(171, 42);
            btnEditarDados.TabIndex = 3;
            btnEditarDados.Text = "Editar Dados";
            btnEditarDados.TextAlign = ContentAlignment.MiddleRight;
            btnEditarDados.UseVisualStyleBackColor = false;
            // 
            // btnEliminarAluno
            // 
            btnEliminarAluno.BackColor = Color.FromArgb(192, 0, 0);
            btnEliminarAluno.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminarAluno.ForeColor = Color.White;
            btnEliminarAluno.Image = (Image)resources.GetObject("btnEliminarAluno.Image");
            btnEliminarAluno.ImageAlign = ContentAlignment.MiddleLeft;
            btnEliminarAluno.Location = new Point(419, 69);
            btnEliminarAluno.Name = "btnEliminarAluno";
            btnEliminarAluno.Size = new Size(172, 42);
            btnEliminarAluno.TabIndex = 3;
            btnEliminarAluno.Text = "Eliminar Aluno";
            btnEliminarAluno.TextAlign = ContentAlignment.MiddleRight;
            btnEliminarAluno.UseVisualStyleBackColor = false;
            // 
            // btnCadastrarAluno
            // 
            btnCadastrarAluno.BackColor = Color.Blue;
            btnCadastrarAluno.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCadastrarAluno.ForeColor = Color.White;
            btnCadastrarAluno.Image = (Image)resources.GetObject("btnCadastrarAluno.Image");
            btnCadastrarAluno.ImageAlign = ContentAlignment.MiddleLeft;
            btnCadastrarAluno.Location = new Point(606, 69);
            btnCadastrarAluno.Name = "btnCadastrarAluno";
            btnCadastrarAluno.Size = new Size(179, 42);
            btnCadastrarAluno.TabIndex = 3;
            btnCadastrarAluno.Text = "Cadastrar Aluno";
            btnCadastrarAluno.TextAlign = ContentAlignment.MiddleRight;
            btnCadastrarAluno.UseVisualStyleBackColor = false;
            // 
            // dgvAlunos
            // 
            dgvAlunos.AllowUserToAddRows = false;
            dgvAlunos.AllowUserToDeleteRows = false;
            dgvAlunos.AllowUserToResizeRows = false;
            dgvAlunos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlunos.BackgroundColor = Color.White;
            dgvAlunos.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.Blue;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAlunos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAlunos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlunos.Columns.AddRange(new DataGridViewColumn[] { colRegisto, colNome, colGenero, colClasse, colTurma, colCurso });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = Color.LightSteelBlue;
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAlunos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAlunos.EnableHeadersVisualStyles = false;
            dgvAlunos.GridColor = Color.Gainsboro;
            dgvAlunos.Location = new Point(12, 117);
            dgvAlunos.MultiSelect = false;
            dgvAlunos.Name = "dgvAlunos";
            dgvAlunos.ReadOnly = true;
            dgvAlunos.RowHeadersVisible = false;
            dgvAlunos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlunos.Size = new Size(801, 147);
            dgvAlunos.TabIndex = 4;
            dgvAlunos.CellClick += dgvAlunos_CellClick;
            // 
            // colRegisto
            // 
            colRegisto.DataPropertyName = "NumeroRegistro";
            colRegisto.HeaderText = "Nº Registo";
            colRegisto.Name = "colRegisto";
            colRegisto.ReadOnly = true;
            // 
            // colNome
            // 
            colNome.DataPropertyName = "NomeCompleto";
            colNome.HeaderText = "Nome Completo";
            colNome.Name = "colNome";
            colNome.ReadOnly = true;
            // 
            // colGenero
            // 
            colGenero.DataPropertyName = "Genero";
            colGenero.HeaderText = "Género";
            colGenero.Name = "colGenero";
            colGenero.ReadOnly = true;
            // 
            // colClasse
            // 
            colClasse.DataPropertyName = "Classe";
            colClasse.HeaderText = "Classe";
            colClasse.Name = "colClasse";
            colClasse.ReadOnly = true;
            // 
            // colTurma
            // 
            colTurma.DataPropertyName = "Turma";
            colTurma.HeaderText = "Turma";
            colTurma.Name = "colTurma";
            colTurma.ReadOnly = true;
            // 
            // colCurso
            // 
            colCurso.DataPropertyName = "Curso";
            colCurso.HeaderText = "Curso";
            colCurso.Name = "colCurso";
            colCurso.ReadOnly = true;
            // 
            // grpDadosAluno
            // 
            grpDadosAluno.BackColor = Color.White;
            grpDadosAluno.Controls.Add(txtDadosTelefone);
            grpDadosAluno.Controls.Add(txtDadosNascimento);
            grpDadosAluno.Controls.Add(txtDadosCurso);
            grpDadosAluno.Controls.Add(txtDadosTurma);
            grpDadosAluno.Controls.Add(txtDadosGenero);
            grpDadosAluno.Controls.Add(txtDadosClasse);
            grpDadosAluno.Controls.Add(txtDadosNome);
            grpDadosAluno.Controls.Add(txtDadosRegisto);
            grpDadosAluno.Controls.Add(lblDadosTelefone);
            grpDadosAluno.Controls.Add(lblDadosNascimento);
            grpDadosAluno.Controls.Add(lblDadosCurso);
            grpDadosAluno.Controls.Add(lblDadosGenero);
            grpDadosAluno.Controls.Add(lblDadosTurma);
            grpDadosAluno.Controls.Add(lblDadosNome);
            grpDadosAluno.Controls.Add(lblDadosClasse);
            grpDadosAluno.Controls.Add(lblDadosRegisto);
            grpDadosAluno.Controls.Add(picFotoAluno);
            grpDadosAluno.Location = new Point(13, 271);
            grpDadosAluno.Name = "grpDadosAluno";
            grpDadosAluno.Size = new Size(802, 158);
            grpDadosAluno.TabIndex = 5;
            grpDadosAluno.TabStop = false;
            grpDadosAluno.Text = "Dados do Aluno";
            // 
            // txtDadosTelefone
            // 
            txtDadosTelefone.Location = new Point(582, 125);
            txtDadosTelefone.Name = "txtDadosTelefone";
            txtDadosTelefone.ReadOnly = true;
            txtDadosTelefone.Size = new Size(190, 23);
            txtDadosTelefone.TabIndex = 2;
            // 
            // txtDadosNascimento
            // 
            txtDadosNascimento.Location = new Point(303, 125);
            txtDadosNascimento.Name = "txtDadosNascimento";
            txtDadosNascimento.ReadOnly = true;
            txtDadosNascimento.Size = new Size(180, 23);
            txtDadosNascimento.TabIndex = 2;
            // 
            // txtDadosCurso
            // 
            txtDadosCurso.Location = new Point(582, 89);
            txtDadosCurso.Name = "txtDadosCurso";
            txtDadosCurso.ReadOnly = true;
            txtDadosCurso.Size = new Size(190, 23);
            txtDadosCurso.TabIndex = 2;
            // 
            // txtDadosTurma
            // 
            txtDadosTurma.Location = new Point(582, 51);
            txtDadosTurma.Name = "txtDadosTurma";
            txtDadosTurma.ReadOnly = true;
            txtDadosTurma.Size = new Size(190, 23);
            txtDadosTurma.TabIndex = 2;
            // 
            // txtDadosGenero
            // 
            txtDadosGenero.Location = new Point(303, 89);
            txtDadosGenero.Name = "txtDadosGenero";
            txtDadosGenero.ReadOnly = true;
            txtDadosGenero.Size = new Size(180, 23);
            txtDadosGenero.TabIndex = 2;
            // 
            // txtDadosClasse
            // 
            txtDadosClasse.Location = new Point(582, 15);
            txtDadosClasse.Name = "txtDadosClasse";
            txtDadosClasse.ReadOnly = true;
            txtDadosClasse.Size = new Size(190, 23);
            txtDadosClasse.TabIndex = 2;
            // 
            // txtDadosNome
            // 
            txtDadosNome.Location = new Point(303, 51);
            txtDadosNome.Name = "txtDadosNome";
            txtDadosNome.ReadOnly = true;
            txtDadosNome.Size = new Size(180, 23);
            txtDadosNome.TabIndex = 2;
            // 
            // txtDadosRegisto
            // 
            txtDadosRegisto.Location = new Point(303, 15);
            txtDadosRegisto.Name = "txtDadosRegisto";
            txtDadosRegisto.ReadOnly = true;
            txtDadosRegisto.Size = new Size(180, 23);
            txtDadosRegisto.TabIndex = 2;
            // 
            // lblDadosTelefone
            // 
            lblDadosTelefone.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosTelefone.Location = new Point(509, 129);
            lblDadosTelefone.Name = "lblDadosTelefone";
            lblDadosTelefone.Size = new Size(69, 19);
            lblDadosTelefone.TabIndex = 1;
            lblDadosTelefone.Text = "Telefone:";
            // 
            // lblDadosNascimento
            // 
            lblDadosNascimento.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosNascimento.Location = new Point(148, 129);
            lblDadosNascimento.Name = "lblDadosNascimento";
            lblDadosNascimento.Size = new Size(119, 19);
            lblDadosNascimento.TabIndex = 1;
            lblDadosNascimento.Text = "Data de Nascimento:";
            // 
            // lblDadosCurso
            // 
            lblDadosCurso.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosCurso.Location = new Point(509, 93);
            lblDadosCurso.Name = "lblDadosCurso";
            lblDadosCurso.Size = new Size(38, 19);
            lblDadosCurso.TabIndex = 1;
            lblDadosCurso.Text = "Curso:";
            // 
            // lblDadosGenero
            // 
            lblDadosGenero.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosGenero.Location = new Point(148, 93);
            lblDadosGenero.Name = "lblDadosGenero";
            lblDadosGenero.Size = new Size(88, 19);
            lblDadosGenero.TabIndex = 1;
            lblDadosGenero.Text = "Género:";
            // 
            // lblDadosTurma
            // 
            lblDadosTurma.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosTurma.Location = new Point(509, 55);
            lblDadosTurma.Name = "lblDadosTurma";
            lblDadosTurma.Size = new Size(49, 19);
            lblDadosTurma.TabIndex = 1;
            lblDadosTurma.Text = "Turma:";
            // 
            // lblDadosNome
            // 
            lblDadosNome.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosNome.Location = new Point(148, 55);
            lblDadosNome.Name = "lblDadosNome";
            lblDadosNome.Size = new Size(99, 19);
            lblDadosNome.TabIndex = 1;
            lblDadosNome.Text = "Nome Completo:";
            // 
            // lblDadosClasse
            // 
            lblDadosClasse.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosClasse.Location = new Point(509, 19);
            lblDadosClasse.Name = "lblDadosClasse";
            lblDadosClasse.Size = new Size(38, 19);
            lblDadosClasse.TabIndex = 1;
            lblDadosClasse.Text = "Classe:";
            // 
            // lblDadosRegisto
            // 
            lblDadosRegisto.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDadosRegisto.Location = new Point(148, 19);
            lblDadosRegisto.Name = "lblDadosRegisto";
            lblDadosRegisto.Size = new Size(88, 19);
            lblDadosRegisto.TabIndex = 1;
            lblDadosRegisto.Text = "Nº Registo:";
            // 
            // picFotoAluno
            // 
            picFotoAluno.BackColor = Color.WhiteSmoke;
            picFotoAluno.BorderStyle = BorderStyle.FixedSingle;
            picFotoAluno.Location = new Point(9, 19);
            picFotoAluno.Name = "picFotoAluno";
            picFotoAluno.Size = new Size(122, 134);
            picFotoAluno.SizeMode = PictureBoxSizeMode.Zoom;
            picFotoAluno.TabIndex = 0;
            picFotoAluno.TabStop = false;
            // 
            // btnsair
            // 
            btnsair.BackColor = Color.FromArgb(192, 0, 0);
            btnsair.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnsair.ForeColor = Color.White;
            btnsair.Image = (Image)resources.GetObject("btnsair.Image");
            btnsair.ImageAlign = ContentAlignment.MiddleLeft;
            btnsair.Location = new Point(719, 430);
            btnsair.Name = "btnsair";
            btnsair.Size = new Size(95, 30);
            btnsair.TabIndex = 16;
            btnsair.Text = "Sair";
            btnsair.TextAlign = ContentAlignment.MiddleRight;
            btnsair.UseVisualStyleBackColor = false;
            btnsair.Click += btnsair_Click;
            // 
            // btnvoltar
            // 
            btnvoltar.BackColor = Color.FromArgb(0, 0, 64);
            btnvoltar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnvoltar.ForeColor = Color.White;
            btnvoltar.Image = (Image)resources.GetObject("btnvoltar.Image");
            btnvoltar.ImageAlign = ContentAlignment.MiddleLeft;
            btnvoltar.Location = new Point(622, 431);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(91, 30);
            btnvoltar.TabIndex = 17;
            btnvoltar.Text = "Voltar";
            btnvoltar.TextAlign = ContentAlignment.MiddleRight;
            btnvoltar.UseVisualStyleBackColor = false;
            btnvoltar.Click += btnvoltar_Click;
            // 
            // FormGeAlunos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(827, 460);
            Controls.Add(btnvoltar);
            Controls.Add(btnsair);
            Controls.Add(grpDadosAluno);
            Controls.Add(dgvAlunos);
            Controls.Add(btnCadastrarAluno);
            Controls.Add(btnEliminarAluno);
            Controls.Add(btnEditarDados);
            Controls.Add(btnConsultarDados);
            Controls.Add(panel1);
            Name = "FormGeAlunos";
            Text = "FormGeAlunos";
            Load += FormGeAlunos_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAlunos).EndInit();
            grpDadosAluno.ResumeLayout(false);
            grpDadosAluno.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picFotoAluno).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private TextBox txtPesquisarAluno;
        private Button btnPesquisar;
        private Button btnConsultarDados;
        private Button btnEditarDados;
        private Button btnEliminarAluno;
        private Button btnCadastrarAluno;
        private DataGridView dgvAlunos;
        private GroupBox grpDadosAluno;
        private Label lblDadosRegisto;
        private PictureBox picFotoAluno;
        private Label lblDadosNascimento;
        private Label lblDadosGenero;
        private Label lblDadosNome;
        private TextBox txtDadosTelefone;
        private TextBox txtDadosNascimento;
        private TextBox txtDadosCurso;
        private TextBox txtDadosTurma;
        private TextBox txtDadosGenero;
        private TextBox txtDadosClasse;
        private TextBox txtDadosNome;
        private TextBox txtDadosRegisto;
        private Label lblDadosTelefone;
        private Label lblDadosCurso;
        private Label lblDadosTurma;
        private Label lblDadosClasse;
        private Button btnsair;
        private Button btnvoltar;
        private DataGridViewTextBoxColumn colRegisto;
        private DataGridViewTextBoxColumn colNome;
        private DataGridViewTextBoxColumn colGenero;
        private DataGridViewTextBoxColumn colClasse;
        private DataGridViewTextBoxColumn colTurma;
        private DataGridViewTextBoxColumn colCurso;
    }
}