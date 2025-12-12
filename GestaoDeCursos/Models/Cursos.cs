using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations;

namespace GestaoDeCursos.Models
{
    public class Cursos
    {
        [Key]
        public int CursoId { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public int CargaHoraria { get; set; }
        public bool Ativo { get; set; }

        [JsonIgnore]
        public ICollection<Matriculas> Matriculas {get; set; } = new List<Matriculas>();
    }
}