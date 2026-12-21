using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Gestao_de_aluno_ZJ
{
    public partial class FrmCadastrarAluno : Form
    {
        public FrmCadastrarAluno()
        {
            InitializeComponent();
        }

        private void FrmCadastrarAluno_Load(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void guardar_Click(object sender, EventArgs e)
        {
            string registro = txtRegisto.Text.Trim();
            string nome = txtcompleto.Text.Trim();
            string genero = cmbgenero.Text.Trim();
            string classe = cmbclasse.Text.Trim();
            string curso = cmbcurso.Text.Trim();
            string turma = cmbturma.Text.Trim();
            string telefone = txttelefone.Text.Trim();
            string pai = txtpai.Text.Trim();
            string mae = txtmae.Text.Trim();
            string contacto = txtcontacto.Text.Trim();
            string responsavel = textResponsavel.Text.Trim();

            if (string.IsNullOrWhiteSpace(registro) ||
                string.IsNullOrWhiteSpace(nome) ||
                string.IsNullOrWhiteSpace(genero) ||
                string.IsNullOrWhiteSpace(classe) ||
                string.IsNullOrWhiteSpace(curso) ||
                string.IsNullOrWhiteSpace(turma))
            {
                MessageBox.Show("Preencha os campos obrigatórios!");
                return;
            }

            DateTime dataNascimento;

            if (!DateTime.TryParseExact(
                txtnascimento.Text.Trim(),
                "dd/MM/yyyy",
                CultureInfo.GetCultureInfo("pt-PT"),
                DateTimeStyles.None,
                out dataNascimento))
            {
                MessageBox.Show("Introduza uma data válida!");
                return;
            }

            try
            {
                using (SqlConnection conexao = new Conexao().ObterConexao())
                {
                    conexao.Open();

                    string sql = @"INSERT INTO dbo.Aluno
        (NumeroRegistro, NomeCompleto, Genero, Classe, Curso, Turma,
         Telefone, Pai, Mae, Contacto, Responsavel, DataNascimento)
        VALUES
        (@registro, @nome, @genero, @classe, @curso, @turma,
         @telefone, @pai, @mae, @contacto, @responsavel, @dataNascimento)";

                    using (SqlCommand comando = new SqlCommand(sql, conexao))
                    {
                        comando.Parameters.AddWithValue("@registro", registro);
                        comando.Parameters.AddWithValue("@nome", nome);
                        comando.Parameters.AddWithValue("@genero", genero);
                        comando.Parameters.AddWithValue("@classe", classe);
                        comando.Parameters.AddWithValue("@curso", curso);
                        comando.Parameters.AddWithValue("@turma", turma);
                        comando.Parameters.AddWithValue("@telefone", telefone);
                        comando.Parameters.AddWithValue("@pai", pai);
                        comando.Parameters.AddWithValue("@mae", mae);
                        comando.Parameters.AddWithValue("@contacto", contacto);
                        comando.Parameters.AddWithValue("@responsavel", responsavel);
                        comando.Parameters.AddWithValue("@dataNascimento", dataNascimento);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Aluno guardado com sucesso!",
                    "Sistema de Gestão de Alunos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar aluno: " + ex.Message);
            }

        }

        private void limpar_dados(object sender, EventArgs e)
        {
            txtRegisto.Clear();
            txtcompleto.Clear();
            txtcontacto.Clear();
            txtmae.Clear();
            txtnascimento.Clear();
            txtpai.Clear();
            txttelefone.Clear();
            textResponsavel.Clear();

            cmbclasse.SelectedIndex = -1;
            cmbcurso.SelectedIndex = -1;
            cmbgenero.SelectedIndex = -1;
            cmbturma.SelectedIndex = -1;


            picfoto.Image = null;

        }

        private void bntVoltar_Click(object sender, EventArgs e)
        {
            Form1 FrmCadastrarAluno = new Form1();

            FrmCadastrarAluno.Show();
            this.Close();
        }

        private void bntsair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void bntcarregarfoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrirFoto = new OpenFileDialog();
            abrirFoto.Title = "Seleciona a Fotografia o Aluno";
            abrirFoto.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";

            if (abrirFoto.ShowDialog() == DialogResult.OK)
            {
                if (picfoto == null)
                {
                    MessageBox.Show("O PictureBox não foi inicializado!");
                    return;

                }
                try
                {
                    Image imagem = Image.FromFile(abrirFoto.FileName);
                    picfoto.Image?.Dispose();
                    
                    picfoto.Image = new Bitmap(imagem);

                    picfoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao carregar imagem: " + ex.Message);

                }
            }

        }

        private void bntremover_Click(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void contacto_TextChanged(object sender, EventArgs e)
        {

        }

        private void nome_mae_TextChanged(object sender, EventArgs e)
        {

        }

        private void nome_pai_TextChanged(object sender, EventArgs e)
        {

        }

        private void genero_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtresponsavel(object sender, EventArgs e)
        {

        }

        private void btnTestarConexao_Click(object sender, EventArgs e)
        {
            //Conexao conexao = new Conexao();
           // if (conexao.Testa rConexao()) 
            
           // {
                MessageBox.Show("Conexao estabelecida com sucesso");
           // }
           // else
           // {
                MessageBox.Show("Falha na conexao com o banco de Dados");
           // }
        }
    }
}
