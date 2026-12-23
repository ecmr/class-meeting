namespace AulaOnline.Domain.Entities;

public class AulaParticipante
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AulaId { get; set; }
    public Aula Aula { get; set; } = null!;
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public bool MicHabilitado { get; set; } = false;
    public bool CameraHabilitada { get; set; } = false;

    public DateTime? EntrouEm { get; set; }
    public DateTime? SaiuEm { get; set; }
}
