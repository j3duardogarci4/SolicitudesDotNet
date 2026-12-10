using Solicitudes.Domain.Entities;
using Solicitudes.Domain.Enums;

namespace Solicitudes.Domain.Tests;

public class SolicitudTests
{
    [Fact]
    public void CrearSolicitud_DebeConservarLosDatosRecibidos()
    {
        var usuarioId = Guid.NewGuid();
        var sedeOrigenId = Guid.NewGuid();
        var descripcion = "Solicitud de prueba";

        var solicitud = new Solicitud(descripcion, usuarioId, sedeOrigenId);

        Assert.Equal(descripcion, solicitud.Descripcion);
        Assert.Equal(usuarioId, solicitud.UsuarioCreadorId);
        Assert.NotEqual(Guid.Empty, solicitud.Id);
    }

    [Fact]
    public void CrearSolicitud_DebeIniciarEnEstadoBorrador()
    {
        var solicitud = new Solicitud(
                                    "Solicitud de prueba",
                                    Guid.NewGuid(),
                                    Guid.NewGuid());

        Assert.Equal(EstadoSolicitud.Borrador, solicitud.Estado);
    }
    [Fact]
    public void CrearSolicitud_DebeConservarLaSedeDeOrigen()
    { 
        var sedeId = Guid.NewGuid();
        var solicitud = new Solicitud(
           "Solicitud de prueba",
           Guid.NewGuid(),
           sedeId);
        Assert.Equal(sedeId, solicitud.SedeOrigenId);
    }

    [Fact]
    public void CrearSolicitud_SinUsuarioCreador_DebeFallar()
    {
        var excepcion = Assert.Throws<ArgumentException>(() =>
            new Solicitud(
                "Solicitud de prueba",
                Guid.Empty,
                Guid.NewGuid()));

        Assert.Equal("usuarioCreadorId", excepcion.ParamName);
    }

   [Fact]
   public void CrearSolicitud_SinSedeDeOrigen_DebeFallar()
   {
    var excepcion = Assert.Throws<ArgumentException>(() =>
        new Solicitud(
            "Solicitud de prueba",
            Guid.NewGuid(),
            Guid.Empty));

    Assert.Equal("sedeOrigenId", excepcion.ParamName);
   }

   [Theory]
   [InlineData("")]
   [InlineData("   ")]
   public void CrearSolicitud_SinDescripcion_DebeFallar(string descripcion)
   {
        var excepcion = Assert.Throws<ArgumentException>(() =>
            new Solicitud(
                descripcion,
                Guid.NewGuid(),
                Guid.NewGuid()));

        Assert.Equal("descripcion", excepcion.ParamName);
   }
   [Fact]
public void EnviarSolicitud_DebeCambiarEstadoAEnviada()
{
    var solicitud = new Solicitud(
        "Solicitud de prueba",
        Guid.NewGuid(),
        Guid.NewGuid());

    solicitud.Enviar();

    Assert.Equal(EstadoSolicitud.Enviada, solicitud.Estado);
}

[Fact]
public void IniciarRevision_DebeCambiarEstadoAEnRevision()
{
    var solicitud = new Solicitud(
        "Solicitud de prueba",
        Guid.NewGuid(),
        Guid.NewGuid());

    solicitud.Enviar();
    solicitud.IniciarRevision();

    Assert.Equal(EstadoSolicitud.EnRevision, solicitud.Estado);
}
[Fact]
public void AprobarSolicitud_DebeCambiarEstadoAAprobada()
{
    var solicitud = new Solicitud(
        "Solicitud de prueba",
        Guid.NewGuid(),
        Guid.NewGuid());

    solicitud.Enviar();
    solicitud.IniciarRevision();
    solicitud.Aprobar();

    Assert.Equal(EstadoSolicitud.Aprobada, solicitud.Estado);
}

[Fact]
public void RechazarSolicitud_DebeCambiarEstadoARechazada()
{
    var solicitud = new Solicitud(
        "Solicitud de prueba",
        Guid.NewGuid(),
        Guid.NewGuid());

    solicitud.Enviar();
    solicitud.IniciarRevision();
    solicitud.Rechazar();

    Assert.Equal(EstadoSolicitud.Rechazada, solicitud.Estado);
}



[Fact]
public void RegistrarTomaConocimiento_SolicitudAprobada_DebeCerrarSolicitud()
{
    var usuarioId = Guid.NewGuid();

    var solicitud = new Solicitud(
        "Solicitud de prueba",
        usuarioId,
        Guid.NewGuid());

    solicitud.Enviar();
    solicitud.IniciarRevision();
    solicitud.Aprobar();

    solicitud.RegistrarTomaConocimiento(usuarioId);

    Assert.Equal(EstadoSolicitud.Cerrada, solicitud.Estado);
    Assert.NotNull(solicitud.FechaTomaConocimiento);
}

[Fact]
public void RegistrarTomaConocimiento_SolicitudRechazada_DebeCerrarSolicitud()
{
    var usuarioId = Guid.NewGuid();

    var solicitud = new Solicitud(
        "Solicitud de prueba",
        usuarioId,
        Guid.NewGuid());

    solicitud.Enviar();
    solicitud.IniciarRevision();
    solicitud.Rechazar();

    solicitud.RegistrarTomaConocimiento(usuarioId);

    Assert.Equal(EstadoSolicitud.Cerrada, solicitud.Estado);
    Assert.NotNull(solicitud.FechaTomaConocimiento);
}

}

