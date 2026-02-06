using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sistemaconcursos.API.Entities
{
    public class Topicos
    {
        public int Id { get; set; }
        public String Nome { get; set; } = String.Empty;

        // Relacionamento com Materias
        public int MateriasId { get; set; }
        public Materias? Materias { get; set; } // referencia para a materia do topico
    }
}