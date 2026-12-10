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
    public DateTime? FechaTomaConocimiento { get; private set; }

    public void RegistrarTomaConocimiento(Guid usuarioId)
    {
        if (usuarioId != UsuarioCreadorId)
            throw new ArgumentException(
                "Solo el usuario creador puede registrar el conocimiento del rechazo.",
                nameof(usuarioId));

        if (Estado != EstadoSolicitud.Aprobada &&  Estado != EstadoSolicitud.Rechazada)
            throw new InvalidOperationException(
            "Solo se puede registrar el conocimiento de una solicitud aprobada o rechazada.");

        FechaTomaConocimiento = DateTime.UtcNow;
        Estado = EstadoSolicitud.Cerrada;
    }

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
        
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException(
                "La descripción es obligatoria.",
                nameof(descripcion));

        Id = Guid.NewGuid();
        Descripcion = descripcion;
        FechaCreacion = DateTime.UtcNow;
        Estado = EstadoSolicitud.Borrador;
        UsuarioCreadorId = usuarioCreadorId;
        SedeOrigenId = sedeOrigenId;
    }

    public void Enviar()
{
    if (Estado != EstadoSolicitud.Borrador)
        throw new InvalidOperationException(
            "Solo se puede enviar una solicitud en borrador.");

    Estado = EstadoSolicitud.Enviada;
}

public void IniciarRevision()
{
    if (Estado != EstadoSolicitud.Enviada)
        throw new InvalidOperationException(
            "Solo se puede iniciar la revisión de una solicitud enviada.");

    Estado = EstadoSolicitud.EnRevision;
}

public void Aprobar()
{
    if (Estado != EstadoSolicitud.EnRevision)
        throw new InvalidOperationException(
            "Solo se puede aprobar una solicitud en revisión.");

    Estado = EstadoSolicitud.Aprobada;
}

public void Rechazar()
{
    if (Estado != EstadoSolicitud.EnRevision)
        throw new InvalidOperationException(
            "Solo se puede rechazar una solicitud en revisión.");

    Estado = EstadoSolicitud.Rechazada;
}


}
