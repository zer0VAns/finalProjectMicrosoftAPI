using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Linq;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var app = builder.Build();

// 1. Error handling primero
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2. Autenticación
app.UseMiddleware<SimpleAuthMiddleware>();

// 3. Logging al final
app.UseMiddleware<LoggingMiddleware>();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();


public static class UsuarioRepository
{
    private static List<Usuario> _usuarios = new List<Usuario>()
    {
        new Usuario { Id = 1, Nombre = "Juan Pérez", Email = "juan@test.com", Edad = 30 },
        new Usuario { Id = 2, Nombre = "Ana Gómez", Email = "ana@test.com", Edad = 25 }
    };

    private static int _nextId = 3;

    public static List<Usuario> ObtenerTodos() => _usuarios;

    public static Usuario? ObtenerPorId(int id) =>
        _usuarios.FirstOrDefault(u => u.Id == id);

    public static Usuario Crear(Usuario usuario)
    {
        usuario.Id = _nextId++;
        _usuarios.Add(usuario);
        return usuario;
    }

    public static bool Actualizar(int id, Usuario usuarioActualizado)
    {
        var usuario = ObtenerPorId(id);
        if (usuario == null) return false;

        usuario.Nombre = usuarioActualizado.Nombre;
        usuario.Email = usuarioActualizado.Email;
        usuario.Edad = usuarioActualizado.Edad;

        return true;
    }

    public static bool Eliminar(int id)
    {
        var usuario = ObtenerPorId(id);
        if (usuario == null) return false;

        _usuarios.Remove(usuario);
        return true;
    }
}

[ApiController]
[Route("usuarios")]
public class UsuariosController : ControllerBase
{
    [HttpGet]
    public IActionResult GetUsuarios()
    {
        try
        {
            return Ok(UsuarioRepository.ObtenerTodos());
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetUsuario(int id)
    {
        try
        {
            var usuario = UsuarioRepository.ObtenerPorId(id);
            if (usuario == null) return NotFound("Usuario no encontrado");

            return Ok(usuario);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpPost]
    public IActionResult CrearUsuario([FromBody] Usuario usuario)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var nuevo = UsuarioRepository.Crear(usuario);
            return CreatedAtAction(nameof(GetUsuario), new { id = nuevo.Id }, nuevo);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult ActualizarUsuario(int id, [FromBody] Usuario usuario)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var actualizado = UsuarioRepository.Actualizar(id, usuario);
            if (!actualizado) return NotFound("Usuario no encontrado");

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public IActionResult EliminarUsuario(int id)
    {
        try
        {
            var eliminado = UsuarioRepository.Eliminar(id);
            if (!eliminado) return NotFound("Usuario no encontrado");

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Error interno: {ex.Message}");
        }
    }
}

public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MinLength(2)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Range(1, 120)]
    public int Edad { get; set; }
}