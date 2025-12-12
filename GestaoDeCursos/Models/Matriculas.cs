using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace GestaoDeCursos.Models
{
    public class Matriculas
    {
    
    [Key]
     public int Id { get; set; }   
     public DateTime DataMatricula { get; set; }
     public int AlunoId { get; set; }
     public int CursoId { get; set; }

    [JsonIgnore]
     public Alunos? Aluno { get; set; }
     [JsonIgnore]
     public Cursos? Curso { get; set; }
    }
}