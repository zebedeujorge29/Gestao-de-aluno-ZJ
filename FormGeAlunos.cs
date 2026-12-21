using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Gestao_de_aluno_ZJ
{
    public partial class FormGeAlunos : Form
    {
        public FormGeAlunos()
        {
            InitializeComponent();
        }

        private void CarregarAluno()
        {

            try
            {
                using (SqlConnection conexao = new Conexao().ObterConexao())
                {
                    string consulta = @"SELECT 
                     NumeroRegistro, 
                     NomeCompleto,
                     Genero,
                     DataNascimento,
                     Classe,
                     Turma,
                      Curso,
                       Telefone
                        FROM dbo.Aluno";

                    SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conexao);

                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);
                    dgvAlunos.DataSource = tabela;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar alunos:" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnsair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            Form1 FormGeAlunos = new Form1();

            FormGeAlunos.Show();
            this.Close();
        }

        private void FormGeAlunos_Load(object sender, EventArgs e)
        {
            CarregarAluno();
        }

        private void dgvAlunos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView aluno = (DataRowView)dgvAlunos.Rows[e.RowIndex].DataBoundItem;

            txtDadosRegisto.Text = Convert.ToString(aluno["NumeroRegistro"]);
            txtDadosNome.Text = Convert.ToString(aluno["NomeCompleto"]);
            txtDadosGenero.Text = Convert.ToString(aluno["Genero"]);
            txtDadosClasse.Text = Convert.ToString(aluno["Classe"]);
            txtDadosTurma.Text = Convert.ToString(aluno["Turma"]);
            txtDadosCurso.Text = Convert.ToString(aluno["Curso"]);
            txtDadosTelefone.Text = Convert.ToString(aluno["Telefone"]);

            object data = aluno["DataNascimento"];

            if (data != null && data != DBNull.Value)
            {
                txtDadosNascimento.Text = Convert.ToDateTime(data).ToString("dd/MM/yyyy");
            } 
            else
            {
                txtDadosNascimento.Clear();
            }
        }

    }
}

