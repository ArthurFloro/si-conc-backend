using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace sistemaconcursos.API.Entities
{
    public class Usuario
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid(); // gera id automaticamente

        [Required]
        [MaxLength(100)]
        public String Nome { get; set; } = string.Empty; // empty string para evitar null

        [Required]
        [EmailAddress] // so aceita email valido
        public String Email { get; set; } = string.Empty;

        [JsonIgnore] // nao expor a senha na API
        public String Password { get; set; } = String.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now; // data de criacao
    }
}