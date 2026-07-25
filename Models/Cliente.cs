using System.ComponentModel.DataAnnotations;

namespace MicroClientes.API.Models
{
    public class Cliente : EntityBase
    {
        [Required]
        [StringLength(30)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Apellido { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Cedula { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(80)]
        public string Email { get; set; } = string.Empty;

        [StringLength(15)]
        public string? Telefono { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public ICollection<DireccionCliente> Direcciones { get; set; }
            = new List<DireccionCliente>();
    }
}