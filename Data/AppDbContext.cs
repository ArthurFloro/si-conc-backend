using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using sistemaconcursos.API.Entities;

namespace sistemaconcursos.API.Data
{
    public class AppDbContext: DbContext
    {
        //construtor para passar as opções de configuração do banco
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // delcarando tabelas existentes no banco
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Materias> Materias { get; set; }
        public DbSet<Topicos> Topicos { get; set; }
        public DbSet<SessaoEstudo> SessoesEstudo { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }   

    }
}