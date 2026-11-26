using Solicitudes.Domain.Enums;

namespace Solicitudes.Domain.Entities;

public class Solicitud
{
    public Guid Id { get; private set; }
    public string Descripcion { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public EstadoSolicitud Estado { get; private set; }
    public Guid UsuarioCreadorId { get; private set; }
    public Guid SedeOrigenId {get; private set;}

    public Solicitud(string descripcion, Guid usuarioCreadorId, Guid sedeOrigenId)
    {
            
        if (usuarioCreadorId == Guid.Empty)
            throw new ArgumentException(
                "El usuario creador es obligatorio.",
                nameof(usuarioCreadorId));

        if (sedeOrigenId == Guid.Empty)
            throw new ArgumentException(
                "La sede de origen es obligatoria.",
                nameof(sedeOrigenId));
        
        Id = Guid.NewGuid();
        Descripcion = descripcion;
        FechaCreacion = DateTime.UtcNow;
        Estado = EstadoSolicitud.Borrador;
        UsuarioCreadorId = usuarioCreadorId;
        SedeOrigenId = sedeOrigenId;
    }
}
