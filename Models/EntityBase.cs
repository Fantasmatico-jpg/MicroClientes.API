using System.ComponentModel.DataAnnotations;

namespace MicroClientes.API.Models
{
    public class EntityBase
    {
        [Key]
        public int Id { get; set; }

        public bool Estado { get; set; } = true;

        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        public DateTime FechaModificacion { get; set; } = DateTime.Now;
    }
}