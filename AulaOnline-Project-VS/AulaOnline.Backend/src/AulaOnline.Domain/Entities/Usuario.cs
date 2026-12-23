using AulaOnline.Domain.Enums;

namespace AulaOnline.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<Turma> TurmasMinistradas { get; set; } = [];
    public ICollection<TurmaAluno> Matriculas { get; set; } = [];
}
