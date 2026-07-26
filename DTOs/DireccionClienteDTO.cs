namespace MicroClientes.API.DTOs
{
    public class DireccionClienteDTO
    {
        public string Provincia { get; set; } = string.Empty;

        public string Ciudad { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public string CodigoPostal { get; set; } = string.Empty;
    }
}