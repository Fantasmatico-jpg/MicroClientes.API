namespace MicroClientes.API.DTOs
{
    public class ClienteResponseDTO
    {
        public string Nombre { get; set; } = string.Empty;

        public string Apellido { get; set; } = string.Empty;

        public string Cedula { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        

        public DateTime FechaNacimiento { get; set; }

        public int Id { get; set; }

        public List<DireccionClienteDTO> Direcciones { get; set; } = new();
    }
}