using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GestaoDeCursos.Models
{
    public class RelatorioDto
    {
        // Este DTO mapeia as colunas que virão do SQL
        public int AlunoId { get; set; }
        public string NomeAluno { get; set; }
        public string NomeCurso { get; set; }
        public int CargaHoraria { get; set; }

    }
}