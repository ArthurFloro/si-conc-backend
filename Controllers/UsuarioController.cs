using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using sistemaconcursos.API.Data;
using sistemaconcursos.API.Entities;

namespace sistemaconcursos.API.Controllers
{

    [Route("api/usuarios")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api:/usuarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> BuscarUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        // POST: api/usuarios
        [HttpPost]
        public async Task<ActionResult<Usuario>> CadastrarUsuarios(Usuario usuario)
        {
            if (usuario.Id == Guid.Empty)
            {
                usuario.Id = Guid.NewGuid();
            }

            usuario.CreatedAt = DateTime.UtcNow;

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync(); // salvando no banco

            return CreatedAtAction(nameof(BuscarUsuarios), new { id = usuario.Id }, usuario); 
        }
    }
}