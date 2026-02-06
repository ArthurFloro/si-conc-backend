using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sistemaconcursos.API.Entities
{
    public class Materias
    {
        public int Id { get; set; }
        public String Nome { get; set; } = String.Empty;
        public String Cor { get; set; } = "#000000"; // cor padrao preta

        // Relacionamento com Usuario
        public Guid UsuarioId { get; set; }
        public Usuario? Usuario { get; set; } // referencia para o usuario dono da materia
    }
}