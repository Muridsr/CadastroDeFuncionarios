using CadastroDeFuncionarios.Entities;
using CadastroDeFuncionarios.Settings;
using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeFuncionarios.Repositories
{
    public class FuncionarioRepository
    {
        private readonly AppSettings _appSettings = new AppSettings();
        public void Inserir(Funcionario funcionario)
        {
            var query = @"
                        INSERT INTO Funcionarios (Id, Nome, Matricula, CPF, Status) 
                        VALUES (@Id, @Nome, @Matricula, @CPF, @Status)";
            using (var connection = new SqlConnection
                     (_appSettings.ConnectionString))
            {
                connection.Execute(query, funcionario);
            }
        }
        public void Alterar(Funcionario funcionario)
        {
            var query = @"
                        UPDATE Funcionarios 
                        SET Nome = @Nome, Matricula = @Matricula, CPF = @CPF, Status = @Status 
                        WHERE Id = @Id";
            using (var connection = new SqlConnection
                     (_appSettings.ConnectionString))
            {
                connection.Execute(query, funcionario);
            }
        }
        public void Excluir(Guid id)
        {
            var query = @"
                        DELETE FROM Funcionarios 
                        WHERE Id = @Id";
            using (var connection = new SqlConnection
                     (_appSettings.ConnectionString))
            {
                connection.Execute(query, new { Id = id });
            }
        }
    }
}
