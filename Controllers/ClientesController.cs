using Microsoft.AspNetCore.Mvc;
using MicroClientes.API.DTOs;
using MicroClientes.API.Models;
using MicroClientes.API.Repositories;

namespace MicroClientes.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteRepository _repository;

        public ClientesController(IClienteRepository repository)
        {
            _repository = repository;
        }

        // ==========================================
        // GET: api/clientes
        // ==========================================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ClienteResponseDTO>>> GetClientes()
        {
            var clientes = await _repository.GetAllAsync();

            var resultado = clientes.Select(c => new ClienteResponseDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Apellido = c.Apellido,
                Cedula = c.Cedula,
                Email = c.Email,
                Telefono = c.Telefono ?? string.Empty,
                FechaNacimiento = c.FechaNacimiento,
                Direcciones = c.Direcciones.Select(d => new DireccionClienteDTO
                {
                    Provincia = d.Provincia,
                    Ciudad = d.Ciudad,
                    Direccion = d.Direccion,
                    CodigoPostal = d.CodigoPostal ?? string.Empty
                }).ToList()
            });

            return Ok(resultado);
        }

        // ==========================================
        // GET: api/clientes/{id}
        // ==========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<ClienteResponseDTO>> GetCliente(int id)
        {
            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            var respuesta = new ClienteResponseDTO
            {
                Id = cliente.Id,
                Nombre = cliente.Nombre,
                Apellido = cliente.Apellido,
                Cedula = cliente.Cedula,
                Email = cliente.Email,
                Telefono = cliente.Telefono ?? string.Empty,
                FechaNacimiento = cliente.FechaNacimiento,
                Direcciones = cliente.Direcciones.Select(d => new DireccionClienteDTO
                {
                    Provincia = d.Provincia,
                    Ciudad = d.Ciudad,
                    Direccion = d.Direccion,
                    CodigoPostal = d.CodigoPostal ?? string.Empty
                }).ToList()
            };

            return Ok(respuesta);
        }
        // ==========================================
        // POST: api/clientes
        // ==========================================
        [HttpPost]
        public async Task<ActionResult> CreateCliente(ClienteRequestDTO dto)
        {
            var cliente = new Cliente
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Cedula = dto.Cedula,
                Email = dto.Email,
                Telefono = dto.Telefono,
                FechaNacimiento = dto.FechaNacimiento,
                Estado = true,
                FechaIngreso = DateTime.Now,
                FechaModificacion = DateTime.Now,
                Direcciones = dto.Direcciones.Select(d => new DireccionCliente
                {
                    Provincia = d.Provincia,
                    Ciudad = d.Ciudad,
                    Direccion = d.Direccion,
                    CodigoPostal = d.CodigoPostal
                }).ToList()
            };

            await _repository.AddAsync(cliente);

            return CreatedAtAction(nameof(GetCliente), new { id = cliente.Id }, null);
        }
        // ==========================================
        // PUT: api/clientes/{id}
        // ==========================================
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCliente(int id, ClienteRequestDTO dto)
        {
            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            cliente.Nombre = dto.Nombre;
            cliente.Apellido = dto.Apellido;
            cliente.Cedula = dto.Cedula;
            cliente.Email = dto.Email;
            cliente.Telefono = dto.Telefono;
            cliente.FechaNacimiento = dto.FechaNacimiento;
            cliente.FechaModificacion = DateTime.Now;

            cliente.Direcciones.Clear();

            foreach (var direccion in dto.Direcciones)
            {
                cliente.Direcciones.Add(new DireccionCliente
                {
                    Provincia = direccion.Provincia,
                    Ciudad = direccion.Ciudad,
                    Direccion = direccion.Direccion,
                    CodigoPostal = direccion.CodigoPostal
                });
            }

            await _repository.UpdateAsync(cliente);

            return NoContent();
        }
                // ==========================================
        // DELETE: api/clientes/{id}
        // ==========================================
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCliente(int id)
        {
            var cliente = await _repository.GetByIdAsync(id);

            if (cliente == null)
                return NotFound();

            await _repository.DeleteAsync(id);

            return NoContent();
        }
                // ==========================================
        // GET: api/clientes?nombre=Carlos
        // ==========================================
        [HttpGet("buscar")]
        public async Task<ActionResult<IEnumerable<ClienteResponseDTO>>> BuscarPorNombre([FromQuery] string nombre)
        {
            var clientes = await _repository.GetAllAsync();

            var resultado = clientes
                .Where(c => c.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .Select(c => new ClienteResponseDTO
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Apellido = c.Apellido,
                    Cedula = c.Cedula,
                    Email = c.Email,
                    Telefono = c.Telefono ?? string.Empty,
                    FechaNacimiento = c.FechaNacimiento,
                    Direcciones = c.Direcciones.Select(d => new DireccionClienteDTO
                    {
                        Provincia = d.Provincia,
                        Ciudad = d.Ciudad,
                        Direccion = d.Direccion,
                        CodigoPostal = d.CodigoPostal ?? string.Empty
                    }).ToList()
                });

            return Ok(resultado);
        }

            }
}