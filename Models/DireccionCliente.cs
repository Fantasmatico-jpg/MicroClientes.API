using System.ComponentModel.DataAnnotations;

namespace MicroClientes.API.Models
{
    public class DireccionCliente : EntityBase
    {
        [Required]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(50)]
        public string Provincia { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Ciudad { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Direccion { get; set; } = string.Empty;

        [StringLength(10)]
        public string? CodigoPostal { get; set; }

        public Cliente? Cliente { get; set; }
    }
}