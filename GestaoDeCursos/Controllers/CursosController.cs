using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestaoDeCursos.Data;
using GestaoDeCursos.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCursos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CursosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cursos>>> GetCursos(){
            return await _context.Cursos.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cursos>> GetCurso(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if(curso == null)
            {
                return NotFound();
            }

            return curso;  
        
        }

        [HttpPost]
        public async Task<ActionResult<Cursos>> PostCurso(Cursos curso)
        {
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            return Ok("Curso " + curso + " criado");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Cursos>> PutCurso(int id, Cursos curso)
        {
            var cursoBanco = _context.Cursos.Find(id);

            if(cursoBanco == null)
                return NotFound();

            cursoBanco.Descricao = curso.Descricao;
            cursoBanco.Matriculas = curso.Matriculas;

            _context.Cursos.Update(cursoBanco);
            _context.SaveChanges();

            return Ok(cursoBanco);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCurso(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null)
            {
                return NotFound();
            }

            _context.Cursos.Remove(curso);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}