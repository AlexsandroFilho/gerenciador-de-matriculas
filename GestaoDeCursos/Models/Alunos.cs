using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace GestaoDeCursos.Models
{
    public class Alunos
    {
        [Key]
        public int AlunoId { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public DateTime DataNascimento { get; set; }
        public bool Ativo { get; set; }

        [JsonIgnore]
        public ICollection<Matriculas> Matriculas {get; set; } = new List<Matriculas>(); 
    }
}