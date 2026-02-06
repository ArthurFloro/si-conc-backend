using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace sistemaconcursos.API.Entities
{
    public class SessaoEstudo
    {
        public int Id { get; set; }
        public DateTime Inicio { get; set; }
        public DateTime? Final { get; set; } // pode ser null se a sessão ainda estiver em andamento
        public int DuracaoMinutos { get; set; } // duração em minutos, calculada quando a sessão for finalizada
        public String? Notas { get; set; } // campo para o usuário adicionar observações sobre a sessão

        public Guid UsuarioId { get; set; }
        public int MateriasId { get; set; }
        public int TopicoId { get; set; }

        // propriedades de navegação
        public Materias? Materias { get; set; }
        public Topicos? Topicos { get; set; }
    }
}