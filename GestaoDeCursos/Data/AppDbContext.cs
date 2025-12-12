using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GestaoDeCursos.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoDeCursos.Data
{
    public class AppDbContext :DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Alunos> Alunos { get; set; }
        public DbSet<Cursos> Cursos { get; set; }
        public DbSet<Matriculas> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configuração para um aluno ter um unico email
        modelBuilder.Entity<Alunos>()
            .HasIndex(a => a.Email) 
            .IsUnique();

        // Configuração do Relacionamento N:N através da Entidade de Junção
        modelBuilder.Entity<Matriculas>()
            .HasOne(m => m.Aluno)            
            .WithMany(a => a.Matriculas)       
            .HasForeignKey(m => m.AlunoId);    
        
        modelBuilder.Entity<Matriculas>()
            .HasOne(m => m.Curso)              
            .WithMany(c => c.Matriculas)       
            .HasForeignKey(m => m.CursoId);    
    }
    }
}