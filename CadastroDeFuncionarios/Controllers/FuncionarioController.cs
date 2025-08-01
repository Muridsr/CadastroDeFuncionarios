using CadastroDeFuncionarios.Entities;
using CadastroDeFuncionarios.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeFuncionarios.Controllers
{
    public class FuncionarioController
    {
        public void CadastrarFuncionario()
        {
            Console.WriteLine("\n*** CADASTRO DE FUNCIONARIO: ***\n");
            var funcionario = new Funcionario();

            Console.Write("DIGITE O NOME DO FUNCIONARIO.........: ");
            funcionario.Nome = Console.ReadLine() ?? string.Empty;

            Console.Write("DIGITE A MATRICULA DO FUNCIONARIO...: ");
            funcionario.Matricula = Console.ReadLine() ?? string.Empty;

            Console.Write("DIGITE O CPF DO FUNCIONARIO..........: ");
            funcionario.CPF = Console.ReadLine() ?? string.Empty;

            Console.WriteLine("STATUS DO FUNCIONARIO: ");
            Console.WriteLine("\t (1) CADASTRADO:");
            Console.WriteLine("\t (2) ALTERADO:");
            Console.WriteLine("\t (3) EXCLUIDO:");

            Console.Write("INFORME O STATUS.......:");
            funcionario.Status = (StatusFuncionario)int.Parse(Console.ReadLine() ?? "1");
            Console.WriteLine("\nFUNCIONARIO CADASTRADO COM SUCESSO!\n");

            funcionario.Status = (StatusFuncionario)int.Parse(Console.ReadLine() ?? "2");
            Console.WriteLine("\nFUNCIONARIO ALTERADO COM SUCESSO!\n");

            funcionario.Status = (StatusFuncionario)int.Parse(Console.ReadLine() ?? "3");
            Console.WriteLine("\nFUNCIONARIO EXCLUIDO COM SUCESSO!\n");
        }
    }
}
