using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient; 

namespace Gestao_de_aluno_ZJ
{
    internal class Conexao
    {
        private string conexaoStringn = @"Data Source=localhost\SQLEXPRESS;
        Initial Catalog=Sistema_de_Gestão_Escolar; Integrated Security=True;
        TrustServerCertificate=True;";

        public SqlConnection ObterConexao()
        {
        return new SqlConnection(conexaoStringn);
        
        }
       
    }
}
