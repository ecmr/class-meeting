namespace AulaOnline.Domain.Entities;

public class Turma
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = string.Empty;
    public Guid ProfessorId { get; set; }
    public Usuario Professor { get; set; } = null!;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public ICollection<TurmaAluno> Alunos { get; set; } = [];
    public ICollection<Aula> Aulas { get; set; } = [];
}
