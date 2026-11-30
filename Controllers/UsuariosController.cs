using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MareaApi.Data;
using MareaApi.Dtos;
using MareaApi.Models;

namespace MareaApi.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UsuariosController : ControllerBase
{
    // conexion con la db
    private readonly ApplicationDbContext _dbContext;
    public UsuariosController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // funcion para registrar un usuario nuevo
    [HttpPost]
    public async Task<ActionResult> CrearUsuario([FromBody] UsuarioDto usuarioDto)
    {
        // elige el rol solo puede ser mesero, cajero o admin
        if (usuarioDto.Rol != "mesero" && usuarioDto.Rol != "cajero" && usuarioDto.Rol != "admin")
        {
            return BadRequest("El rol debe ser mesero, cajero o admin");
        }
        // la contraseña es obligatoria y de min 6 caracteres
        if (usuarioDto.Password == null || usuarioDto.Password.Length < 6)
        {
            return BadRequest("La contraseña debe tener al menos 6 caracteres");
        }
        // busca si ya hay alguien con ese nombre de usuario
        var usuarioExistente = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == usuarioDto.NombreUsuario);
        if (usuarioExistente != null)
        {
            return BadRequest("Ese nombre de usuario ya está registrado");
        }
        //pasa los datos de Usuariodto al modelo
        Usuario usuario = new Usuario();
        usuario.Nombre = usuarioDto.Nombre;
        usuario.NombreUsuario = usuarioDto.NombreUsuario;
        usuario.Rol = usuarioDto.Rol;
        //guarda la contraseña como hash no como texto normal
        var hasher = new PasswordHasher<Usuario>();
        usuario.PasswordHash = hasher.HashPassword(usuario, usuarioDto.Password);
        await _dbContext.Usuarios.AddAsync(usuario);
        await _dbContext.SaveChangesAsync();
        return Ok(usuario);
    }

    // funcion para traer todos los usuarios activos
    [HttpGet]
    public async Task<ActionResult> ObtenerUsuarios()
    {
        List<Usuario> usuarios = await _dbContext.Usuarios.Where(u => u.Activo == true).ToListAsync();
        return Ok(usuarios);
    }
    // Funcion para buscar un usuario por su id
    [HttpGet("{id}")]
    public async Task<ActionResult> ObtenerUsuarioPorId([FromRoute] int id)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.Activo == true);
        if (usuario == null)
        {
            return NotFound();
        }
        return Ok(usuario);
    }

    // Funcion para editar un usuario
    [HttpPut("{id}")]
    public async Task<ActionResult> ActualizarUsuario([FromRoute] int id, [FromBody] UsuarioDto usuarioDto)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.Activo == true);
        if (usuario == null)
        {
            return NotFound();
        }

        if (usuarioDto.Rol != "mesero" && usuarioDto.Rol != "cajero" && usuarioDto.Rol != "admin")
        {
            return BadRequest("El rol debe ser mesero, cajero o admin");
        }

        // revisa que el nombre de usuario no lo tenga otra persona
        var usuarioExistente = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == usuarioDto.NombreUsuario && u.Id != id);
        if (usuarioExistente != null)
        {
            return BadRequest("Ese nombre de usuario ya está registrado");
        }

        // se pasan los datos nuevos
        usuario.Nombre = usuarioDto.Nombre;
        usuario.NombreUsuario = usuarioDto.NombreUsuario;
        usuario.Rol = usuarioDto.Rol;

        // si mandaron contraseña nueva se cambia, si viene vacia se queda la de antes
        if (usuarioDto.Password != null && usuarioDto.Password != "")
        {
            if (usuarioDto.Password.Length < 6)
            {
                return BadRequest("La contraseña debe tener al menos 6 caracteres");
            }
            var hasher = new PasswordHasher<Usuario>();
            usuario.PasswordHash = hasher.HashPassword(usuario, usuarioDto.Password);
        }
        await _dbContext.SaveChangesAsync();
        return Ok(usuario);
    }

    //Funcion para eliminar un usuario
    // no se borra solo se pone Activo en false
    // porque sus ordenes y cortes de caja deben seguir guardados
    [HttpDelete("{id}")]
    public async Task<ActionResult> EliminarUsuario([FromRoute] int id)
    {
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.Id == id && u.Activo == true);
        if (usuario == null)
        {
            return NotFound();
        }
        usuario.Activo = false;
        await _dbContext.SaveChangesAsync();
        return NoContent();
    }

    // funcion para iniciar sesion
    // revisa el usuario y la contraseña y regresa los datos del usuario
    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginDto login)
    {
        // busca al usuario por su nombre de usuario
        var usuario = await _dbContext.Usuarios.FirstOrDefaultAsync(u => u.NombreUsuario == login.NombreUsuario && u.Activo == true);
        if (usuario == null)
        {
            return Unauthorized("Usuario o contraseña incorrectos");
        }
        // compara la contraseña que escribio con el hash guardado
        var hasher = new PasswordHasher<Usuario>();
        var resultado = hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, login.Password);
        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized("Usuario o contraseña incorrectos");
        }
        // si todo esta bien se regresan los datos del usuario
        // y la contraseña no sale por el JsonIgnore
        return Ok(usuario);
    }
}
