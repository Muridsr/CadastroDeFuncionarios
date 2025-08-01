using CadastroDeFuncionarios.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CadastroDeFuncionarios.Entities
{
    public class Funcionario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Nome { get; set; } = string.Empty;
        public string Matricula { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public StatusFuncionario Status { get; set; }

    }
}
