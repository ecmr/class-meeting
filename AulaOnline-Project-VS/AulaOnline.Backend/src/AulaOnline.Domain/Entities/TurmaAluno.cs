namespace AulaOnline.Domain.Entities;

public class TurmaAluno
{
    public Guid TurmaId { get; set; }
    public Turma Turma { get; set; } = null!;
    public Guid AlunoId { get; set; }
    public Usuario Aluno { get; set; } = null!;
    public DateTime MatriculadoEm { get; set; } = DateTime.UtcNow;
}
