using ChatProMaxMap.Services;

namespace ChatProMaxMap.Tests;

/// <summary>
/// Pruebas de presencia: al entrar un usuario debe aparecer un pin (con
/// coordenadas válidas) y al salir debe desaparecer, notificando el cambio.
/// </summary>
public class PresenceServiceTests
{
    [Fact]
    public void Join_AgregaPin_ConCoordenadasValidas()
    {
        var presence = new PresenceService();

        var user = presence.Join("Ana");

        Assert.Single(presence.Users);
        Assert.Equal("Ana", user.Nombre);
        Assert.NotNull(user.Lat);
        Assert.NotNull(user.Lng);
        Assert.InRange(user.Lat!.Value, -60.0, 70.0);
        Assert.InRange(user.Lng!.Value, -170.0, 170.0);
    }

    [Fact]
    public void Join_DisparaOnChange()
    {
        var presence = new PresenceService();
        var cambios = 0;
        presence.OnChange += () => cambios++;

        presence.Join("Ana");

        Assert.Equal(1, cambios);
    }

    [Fact]
    public void Leave_QuitaPin_YDisparaOnChange()
    {
        var presence = new PresenceService();
        var user = presence.Join("Ana");
        var cambios = 0;
        presence.OnChange += () => cambios++;

        presence.Leave(user.Id);

        Assert.Empty(presence.Users);
        Assert.Equal(1, cambios);
    }

    [Fact]
    public void Leave_IdInexistente_NoDisparaOnChange()
    {
        var presence = new PresenceService();
        var cambios = 0;
        presence.OnChange += () => cambios++;

        presence.Leave("no-existe");

        Assert.Equal(0, cambios);
    }

    [Fact]
    public void DosUsuarios_DosPinesDistintos()
    {
        var presence = new PresenceService();

        var ana = presence.Join("Ana");
        var beto = presence.Join("Beto");

        Assert.Equal(2, presence.Users.Count);
        Assert.NotEqual(ana.Id, beto.Id);
    }
}
