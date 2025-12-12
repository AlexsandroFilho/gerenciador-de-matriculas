using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestaoDeCursos.Data;
using GestaoDeCursos.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCursos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AlunosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public AlunosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Alunos>>> GetAlunos(){
            return await _context.Alunos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Alunos>> GetAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if(aluno == null)
                return NotFound();
            
            return aluno;
        }

        [HttpPost]
        public async Task<ActionResult<Alunos>> PostAluno(Alunos aluno)
        {
            _context.Alunos.Add(aluno);
            await _context.SaveChangesAsync();

            return Ok("aluno " + aluno + " criado");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Alunos>> PutAluno(int id, Alunos aluno)
        {
            var alunoBanco = _context.Alunos.Find(id);

            if(alunoBanco == null)
                return NotFound();

            alunoBanco.Nome = aluno.Nome;
            alunoBanco.Email = aluno.Email;

            _context.Alunos.Update(alunoBanco);
            _context.SaveChanges();

            return Ok(alunoBanco);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAluno(int id)
        {
            var aluno = await _context.Alunos.FindAsync(id);
            if (aluno == null)
            {
                return NotFound();
            }

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
    }
}