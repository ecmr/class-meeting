namespace AulaOnline.Domain.Entities;

public class MensagemPrivada
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AulaId { get; set; }
    public Aula Aula { get; set; } = null!;
    public Guid AlunoId { get; set; }
    public Usuario Aluno { get; set; } = null!;
    public Guid RemetenteId { get; set; }
    public Usuario Remetente { get; set; } = null!;
    public string Conteudo { get; set; } = string.Empty;
    public bool Lida { get; set; } = false;
    public DateTime EnviadaEm { get; set; } = DateTime.UtcNow;
}
