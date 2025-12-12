using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using GestaoDeCursos.Models;
using Microsoft.AspNetCore.Mvc;

namespace GestaoDeCursos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RelatorioController : ControllerBase
    {
        private readonly IDbConnection _dbConnection;

        public RelatorioController(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RelatorioController>>> GetRelatorio(int alunoId)
        {
            var sql = @"SELECT a.""AlunoId"", a.""Nome"" AS NomeAluno, c.""Titulo"" AS NomeCurso, c.""CargaHoraria""
                      FROM ""Alunos"" a 
                      JOIN ""Matriculas"" m ON a.""AlunoId"" = m.""AlunoId""
                      JOIN ""Cursos"" c ON m.""CursoId"" = c.""CursoId""
                      WHERE a.""AlunoId"" = @AlunoId; ";

            //Parametro de substituição 
            var parameters = new {AlunoId = alunoId};

            //Executar consulta dapper
            using (IDbConnection connection = _dbConnection)
            {
                var resultado = await connection.QueryAsync<RelatorioDto>(sql, parameters);
                return Ok(resultado);
            }
        }
    }
}