using AulaOnline.Domain.Enums;

namespace AulaOnline.Domain.Entities;

public class Aula
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;
    public string Titulo { get; set; } = string.Empty;
    public string LiveKitRoomName { get; set; } = string.Empty;
    public AulaStatus Status { get; set; } = AulaStatus.Agendada;
    public DateTime? InicioPrevisto { get; set; }
    public DateTime? IniciadaEm { get; set; }
    public DateTime? EncerradaEm { get; set; }

    public ICollection<AulaParticipante> Participantes { get; set; } = [];
    public ICollection<MensagemPrivada> Mensagens { get; set; } = [];
}
