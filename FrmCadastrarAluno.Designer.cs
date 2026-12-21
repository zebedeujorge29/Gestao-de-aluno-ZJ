namespace Gestao_de_aluno_ZJ
{
    partial class FrmCadastrarAluno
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastrarAluno));
            panel1 = new Panel();
            cmbturma = new ComboBox();
            cmbcurso = new ComboBox();
            cmbclasse = new ComboBox();
            cmbgenero = new ComboBox();
            pictureBox2 = new PictureBox();
            txtnascimento = new TextBox();
            txtcompleto = new TextBox();
            txttelefone = new TextBox();
            txtRegisto = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            label14 = new Label();
            txtmae = new TextBox();
            textResponsavel = new TextBox();
            txtcontacto = new TextBox();
            txtpai = new TextBox();
            label10 = new Label();
            responsavel = new Label();
            label12 = new Label();
            label13 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            panel3 = new Panel();
            btnremover_foto = new Button();
            btncarregar_foto = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            picfoto = new PictureBox();
            pictureBox3 = new PictureBox();
            label15 = new Label();
            panel4 = new Panel();
            btnguardar = new Button();
            btnlimpar_campos = new Button();
            btnvoltar = new Button();
            btnsair = new Button();
            flowLayoutPanel2 = new FlowLayoutPanel();
            pictureBox5 = new PictureBox();
            label16 = new Label();
            dateTimePicker1 = new DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picfoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel4.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.GradientInactiveCaption;
            panel1.Controls.Add(cmbturma);
            panel1.Controls.Add(cmbcurso);
            panel1.Controls.Add(cmbclasse);
            panel1.Controls.Add(cmbgenero);
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(txtnascimento);
            panel1.Controls.Add(txtcompleto);
            panel1.Controls.Add(txttelefone);
            panel1.Controls.Add(txtRegisto);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 59);
            panel1.Name = "panel1";
            panel1.Size = new Size(591, 186);
            panel1.TabIndex = 0;
            // 
            // cmbturma
            // 
            cmbturma.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbturma.FormattingEnabled = true;
            cmbturma.Items.AddRange(new object[] { "J14", "J15", "J13", "J10", "J21" });
            cmbturma.Location = new Point(439, 115);
            cmbturma.Name = "cmbturma";
            cmbturma.Size = new Size(125, 23);
            cmbturma.TabIndex = 3;
            // 
            // cmbcurso
            // 
            cmbcurso.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbcurso.FormattingEnabled = true;
            cmbcurso.Items.AddRange(new object[] { "Informática De Gestão", "Contabilidae", "Gestão Empresarial", "Eletrecidade" });
            cmbcurso.Location = new Point(437, 79);
            cmbcurso.Name = "cmbcurso";
            cmbcurso.Size = new Size(126, 23);
            cmbcurso.TabIndex = 3;
            // 
            // cmbclasse
            // 
            cmbclasse.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbclasse.FormattingEnabled = true;
            cmbclasse.Items.AddRange(new object[] { "10 Classe", "11 Classe", "12 Classe", "13 Classe" });
            cmbclasse.Location = new Point(437, 45);
            cmbclasse.Name = "cmbclasse";
            cmbclasse.Size = new Size(125, 23);
            cmbclasse.TabIndex = 3;
            // 
            // cmbgenero
            // 
            cmbgenero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbgenero.FormattingEnabled = true;
            cmbgenero.Items.AddRange(new object[] { "Mascolino", "Feminino" });
            cmbgenero.Location = new Point(155, 149);
            cmbgenero.Name = "cmbgenero";
            cmbgenero.Size = new Size(152, 23);
            cmbgenero.TabIndex = 3;
            cmbgenero.SelectedIndexChanged += genero_SelectedIndexChanged;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Transparent;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(26, -4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(26, 42);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // txtnascimento
            // 
            txtnascimento.BackColor = SystemColors.InactiveBorder;
            txtnascimento.BorderStyle = BorderStyle.FixedSingle;
            txtnascimento.Location = new Point(154, 116);
            txtnascimento.Multiline = true;
            txtnascimento.Name = "txtnascimento";
            txtnascimento.Size = new Size(154, 23);
            txtnascimento.TabIndex = 1;
            txtnascimento.TextChanged += textBox4_TextChanged;
            // 
            // txtcompleto
            // 
            txtcompleto.BackColor = SystemColors.InactiveBorder;
            txtcompleto.BorderStyle = BorderStyle.FixedSingle;
            txtcompleto.Location = new Point(154, 79);
            txtcompleto.Multiline = true;
            txtcompleto.Name = "txtcompleto";
            txtcompleto.Size = new Size(154, 23);
            txtcompleto.TabIndex = 1;
            txtcompleto.TextChanged += textBox2_TextChanged;
            // 
            // txttelefone
            // 
            txttelefone.BackColor = SystemColors.InactiveBorder;
            txttelefone.BorderStyle = BorderStyle.FixedSingle;
            txttelefone.Location = new Point(439, 148);
            txttelefone.Multiline = true;
            txttelefone.Name = "txttelefone";
            txttelefone.Size = new Size(127, 24);
            txttelefone.TabIndex = 1;
            // 
            // txtRegisto
            // 
            txtRegisto.BackColor = SystemColors.InactiveBorder;
            txtRegisto.BorderStyle = BorderStyle.FixedSingle;
            txtRegisto.Location = new Point(154, 45);
            txtRegisto.Multiline = true;
            txtRegisto.Name = "txtRegisto";
            txtRegisto.Size = new Size(154, 24);
            txtRegisto.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(66, 9);
            label5.Name = "label5";
            label5.Size = new Size(166, 21);
            label5.TabIndex = 0;
            label5.Text = "Dados do Estudante";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(27, 152);
            label4.Name = "label4";
            label4.Size = new Size(48, 15);
            label4.TabIndex = 0;
            label4.Text = "Género:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 120);
            label3.Name = "label3";
            label3.Size = new Size(117, 15);
            label3.TabIndex = 0;
            label3.Text = "Data de Nascimento:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 83);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 0;
            label2.Text = "Nome Completo:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(334, 152);
            label9.Name = "label9";
            label9.Size = new Size(54, 15);
            label9.TabIndex = 0;
            label9.Text = "Telefone:";
            label9.Click += label9_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(334, 120);
            label8.Name = "label8";
            label8.Size = new Size(44, 15);
            label8.TabIndex = 0;
            label8.Text = "Turma:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(334, 83);
            label7.Name = "label7";
            label7.Size = new Size(41, 15);
            label7.TabIndex = 0;
            label7.Text = "Curso:";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(334, 48);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 0;
            label6.Text = "Classe:";
            label6.Click += label6_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 48);
            label1.Name = "label1";
            label1.Size = new Size(113, 15);
            label1.TabIndex = 0;
            label1.Text = "Número do Registo:";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.GradientInactiveCaption;
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label14);
            panel2.Controls.Add(txtmae);
            panel2.Controls.Add(textResponsavel);
            panel2.Controls.Add(txtcontacto);
            panel2.Controls.Add(txtpai);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(responsavel);
            panel2.Controls.Add(label12);
            panel2.Controls.Add(label13);
            panel2.Location = new Point(3, 251);
            panel2.Name = "panel2";
            panel2.Size = new Size(591, 127);
            panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(20, -7);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(37, 54);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label14.ForeColor = Color.Navy;
            label14.Location = new Point(66, 13);
            label14.Name = "label14";
            label14.Size = new Size(253, 21);
            label14.TabIndex = 10;
            label14.Text = "Informações Dos Encarregados";
            // 
            // txtmae
            // 
            txtmae.BackColor = SystemColors.InactiveBorder;
            txtmae.BorderStyle = BorderStyle.FixedSingle;
            txtmae.Location = new Point(155, 87);
            txtmae.Multiline = true;
            txtmae.Name = "txtmae";
            txtmae.Size = new Size(154, 23);
            txtmae.TabIndex = 6;
            txtmae.TextChanged += nome_mae_TextChanged;
            // 
            // textResponsavel
            // 
            textResponsavel.BackColor = SystemColors.InactiveBorder;
            textResponsavel.BorderStyle = BorderStyle.FixedSingle;
            textResponsavel.Location = new Point(438, 86);
            textResponsavel.Multiline = true;
            textResponsavel.Name = "textResponsavel";
            textResponsavel.Size = new Size(127, 24);
            textResponsavel.TabIndex = 7;
            textResponsavel.TextChanged += textBox10_TextChanged;
            // 
            // txtcontacto
            // 
            txtcontacto.BackColor = SystemColors.InactiveBorder;
            txtcontacto.BorderStyle = BorderStyle.FixedSingle;
            txtcontacto.Location = new Point(437, 53);
            txtcontacto.Multiline = true;
            txtcontacto.Name = "txtcontacto";
            txtcontacto.Size = new Size(127, 24);
            txtcontacto.TabIndex = 8;
            txtcontacto.TextChanged += contacto_TextChanged;
            // 
            // txtpai
            // 
            txtpai.BackColor = SystemColors.InactiveBorder;
            txtpai.BorderStyle = BorderStyle.FixedSingle;
            txtpai.Location = new Point(155, 53);
            txtpai.Multiline = true;
            txtpai.Name = "txtpai";
            txtpai.Size = new Size(154, 24);
            txtpai.TabIndex = 9;
            txtpai.TextChanged += nome_pai_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(11, 91);
            label10.Name = "label10";
            label10.Size = new Size(141, 15);
            label10.TabIndex = 2;
            label10.Text = "Nome Completo da Mãe:";
            // 
            // responsavel
            // 
            responsavel.AutoSize = true;
            responsavel.Location = new Point(335, 91);
            responsavel.Name = "responsavel";
            responsavel.Size = new Size(75, 15);
            responsavel.TabIndex = 3;
            responsavel.Text = "Responsável:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(335, 56);
            label12.Name = "label12";
            label12.Size = new Size(59, 15);
            label12.TabIndex = 4;
            label12.Text = "Contacto:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(15, 57);
            label13.Name = "label13";
            label13.Size = new Size(133, 15);
            label13.TabIndex = 5;
            label13.Text = "Nome completo do Pai:";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.GradientInactiveCaption;
            panel3.Controls.Add(btnremover_foto);
            panel3.Controls.Add(btncarregar_foto);
            panel3.Controls.Add(flowLayoutPanel1);
            panel3.Controls.Add(pictureBox3);
            panel3.Controls.Add(label15);
            panel3.Location = new Point(600, 60);
            panel3.Name = "panel3";
            panel3.Size = new Size(199, 319);
            panel3.TabIndex = 1;
            // 
            // btnremover_foto
            // 
            btnremover_foto.BackColor = Color.FromArgb(192, 0, 0);
            btnremover_foto.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnremover_foto.ForeColor = Color.White;
            btnremover_foto.Image = (Image)resources.GetObject("btnremover_foto.Image");
            btnremover_foto.ImageAlign = ContentAlignment.MiddleLeft;
            btnremover_foto.Location = new Point(101, 262);
            btnremover_foto.Name = "btnremover_foto";
            btnremover_foto.Size = new Size(95, 40);
            btnremover_foto.TabIndex = 15;
            btnremover_foto.Text = "Remover";
            btnremover_foto.TextAlign = ContentAlignment.MiddleRight;
            btnremover_foto.UseVisualStyleBackColor = false;
            btnremover_foto.Click += bntremover_Click;
            // 
            // btncarregar_foto
            // 
            btncarregar_foto.BackColor = Color.Blue;
            btncarregar_foto.Font = new Font("Segoe UI", 6.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btncarregar_foto.ForeColor = Color.White;
            btncarregar_foto.Image = (Image)resources.GetObject("btncarregar_foto.Image");
            btncarregar_foto.ImageAlign = ContentAlignment.MiddleLeft;
            btncarregar_foto.Location = new Point(5, 262);
            btncarregar_foto.Name = "btncarregar_foto";
            btncarregar_foto.Size = new Size(94, 40);
            btncarregar_foto.TabIndex = 15;
            btncarregar_foto.Text = "Carregar Foto";
            btncarregar_foto.TextAlign = ContentAlignment.MiddleRight;
            btncarregar_foto.UseVisualStyleBackColor = false;
            btncarregar_foto.Click += bntcarregarfoto_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel1.Controls.Add(picfoto);
            flowLayoutPanel1.Location = new Point(8, 50);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(185, 197);
            flowLayoutPanel1.TabIndex = 14;
            // 
            // picfoto
            // 
            picfoto.BorderStyle = BorderStyle.FixedSingle;
            picfoto.Location = new Point(3, 3);
            picfoto.Name = "picfoto";
            picfoto.Size = new Size(173, 184);
            picfoto.SizeMode = PictureBoxSizeMode.Zoom;
            picfoto.TabIndex = 0;
            picfoto.TabStop = false;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.Transparent;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(2, -2);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(58, 40);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 12;
            pictureBox3.TabStop = false;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label15.ForeColor = Color.Blue;
            label15.Location = new Point(58, 9);
            label15.Name = "label15";
            label15.Size = new Size(133, 15);
            label15.TabIndex = 0;
            label15.Text = "Fotografia do Estudante";
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.GradientInactiveCaption;
            panel4.Controls.Add(btnguardar);
            panel4.Controls.Add(btnlimpar_campos);
            panel4.Controls.Add(btnvoltar);
            panel4.Controls.Add(btnsair);
            panel4.Location = new Point(100, 391);
            panel4.Name = "panel4";
            panel4.Size = new Size(524, 56);
            panel4.TabIndex = 2;
            // 
            // btnguardar
            // 
            btnguardar.BackColor = Color.Green;
            btnguardar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnguardar.ForeColor = Color.White;
            btnguardar.Image = (Image)resources.GetObject("btnguardar.Image");
            btnguardar.ImageAlign = ContentAlignment.MiddleLeft;
            btnguardar.Location = new Point(16, 9);
            btnguardar.Name = "btnguardar";
            btnguardar.Size = new Size(95, 40);
            btnguardar.TabIndex = 15;
            btnguardar.Text = "Guardar";
            btnguardar.TextAlign = ContentAlignment.MiddleRight;
            btnguardar.UseVisualStyleBackColor = false;
            btnguardar.Click += guardar_Click;
            // 
            // btnlimpar_campos
            // 
            btnlimpar_campos.BackColor = Color.FromArgb(255, 128, 0);
            btnlimpar_campos.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnlimpar_campos.ForeColor = Color.White;
            btnlimpar_campos.Image = (Image)resources.GetObject("btnlimpar_campos.Image");
            btnlimpar_campos.ImageAlign = ContentAlignment.MiddleLeft;
            btnlimpar_campos.Location = new Point(130, 9);
            btnlimpar_campos.Name = "btnlimpar_campos";
            btnlimpar_campos.Size = new Size(137, 40);
            btnlimpar_campos.TabIndex = 15;
            btnlimpar_campos.Text = "Limpar Campos";
            btnlimpar_campos.TextAlign = ContentAlignment.MiddleRight;
            btnlimpar_campos.UseVisualStyleBackColor = false;
            btnlimpar_campos.Click += limpar_dados;
            // 
            // btnvoltar
            // 
            btnvoltar.BackColor = Color.FromArgb(0, 0, 64);
            btnvoltar.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnvoltar.ForeColor = Color.White;
            btnvoltar.Image = (Image)resources.GetObject("btnvoltar.Image");
            btnvoltar.ImageAlign = ContentAlignment.MiddleLeft;
            btnvoltar.Location = new Point(288, 9);
            btnvoltar.Name = "btnvoltar";
            btnvoltar.Size = new Size(91, 40);
            btnvoltar.TabIndex = 15;
            btnvoltar.Text = "Voltar";
            btnvoltar.TextAlign = ContentAlignment.MiddleRight;
            btnvoltar.UseVisualStyleBackColor = false;
            btnvoltar.Click += bntVoltar_Click;
            // 
            // btnsair
            // 
            btnsair.BackColor = Color.FromArgb(192, 0, 0);
            btnsair.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnsair.ForeColor = Color.White;
            btnsair.Image = (Image)resources.GetObject("btnsair.Image");
            btnsair.ImageAlign = ContentAlignment.MiddleLeft;
            btnsair.Location = new Point(408, 9);
            btnsair.Name = "btnsair";
            btnsair.Size = new Size(95, 40);
            btnsair.TabIndex = 15;
            btnsair.Text = "Sair";
            btnsair.TextAlign = ContentAlignment.MiddleRight;
            btnsair.UseVisualStyleBackColor = false;
            btnsair.Click += bntsair_Click;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.BackColor = Color.Blue;
            flowLayoutPanel2.Controls.Add(pictureBox5);
            flowLayoutPanel2.Controls.Add(label16);
            flowLayoutPanel2.Controls.Add(dateTimePicker1);
            flowLayoutPanel2.Location = new Point(3, 7);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(796, 47);
            flowLayoutPanel2.TabIndex = 3;
            // 
            // pictureBox5
            // 
            pictureBox5.BackColor = Color.Transparent;
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(3, 3);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(49, 44);
            pictureBox5.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox5.TabIndex = 3;
            pictureBox5.TabStop = false;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label16.ForeColor = Color.White;
            label16.Location = new Point(58, 0);
            label16.Name = "label16";
            label16.Size = new Size(185, 25);
            label16.TabIndex = 4;
            label16.Text = "Cadastro de Alunos";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(249, 3);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(253, 23);
            dateTimePicker1.TabIndex = 4;
            // 
            // FrmCadastrarAluno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(flowLayoutPanel2);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FrmCadastrarAluno";
            Text = "FrmCadastrarAluno";
            Load += FrmCadastrarAluno_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picfoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel4.ResumeLayout(false);
            flowLayoutPanel2.ResumeLayout(false);
            flowLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private TextBox txtRegisto;
        private Label label1;
        private Label label2;
        private TextBox txtcompleto;
        private TextBox txtnascimento;
        private Label label4;
        private Label label3;
        private Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private PictureBox pictureBox2;
        private Label label6;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox txttelefone;
        private TextBox txtmae;
        private TextBox textResponsavel;
        private TextBox txtcontacto;
        private TextBox txtpai;
        private Label label10;
        private Label responsavel;
        private Label label12;
        private Label label13;
        private Label label14;
        private PictureBox pictureBox1;
        private Panel panel3;
        private Label label15;
        private PictureBox pictureBox3;
        private FlowLayoutPanel flowLayoutPanel1;
        private PictureBox picfoto;
        private Button btncarregar_foto;
        private Button btnremover_foto;
        private Panel panel4;
        private Button btnguardar;
        private Button btnlimpar_campos;
        private Button btnsair;
        private FlowLayoutPanel flowLayoutPanel2;
        private PictureBox pictureBox5;
        private DateTimePicker dateTimePicker1;
        private Label label16;
        private ComboBox cmbgenero;
        private ComboBox cmbturma;
        private ComboBox cmbcurso;
        private ComboBox cmbclasse;
        private Button btnvoltar;
    }
}