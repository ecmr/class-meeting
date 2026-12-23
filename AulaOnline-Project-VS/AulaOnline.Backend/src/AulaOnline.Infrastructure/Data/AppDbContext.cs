using AulaOnline.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AulaOnline.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Turma> Turmas => Set<Turma>();
    public DbSet<TurmaAluno> TurmasAlunos => Set<TurmaAluno>();
    public DbSet<Aula> Aulas => Set<Aula>();
    public DbSet<AulaParticipante> AulaParticipantes => Set<AulaParticipante>();
    public DbSet<MensagemPrivada> MensagensPrivadas => Set<MensagemPrivada>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("usuarios");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<Turma>(e =>
        {
            e.ToTable("turmas");
            e.HasKey(x => x.Id);
            e.HasOne(x => x.Professor)
             .WithMany(u => u.TurmasMinistradas)
             .HasForeignKey(x => x.ProfessorId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TurmaAluno>(e =>
        {
            e.ToTable("turmas_alunos");
            e.HasKey(x => new { x.TurmaId, x.AlunoId });
            e.HasOne(x => x.Turma).WithMany(t => t.Alunos).HasForeignKey(x => x.TurmaId);
            e.HasOne(x => x.Aluno).WithMany(u => u.Matriculas).HasForeignKey(x => x.AlunoId);
        });

        modelBuilder.Entity<Aula>(e =>
        {
            e.ToTable("aulas");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.LiveKitRoomName).IsUnique();
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasOne(x => x.Turma).WithMany(t => t.Aulas).HasForeignKey(x => x.TurmaId);
        });

        modelBuilder.Entity<AulaParticipante>(e =>
        {
            e.ToTable("aula_participantes");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.AulaId, x.UsuarioId }).IsUnique();
            e.HasOne(x => x.Aula).WithMany(a => a.Participantes).HasForeignKey(x => x.AulaId);
            e.HasOne(x => x.Usuario).WithMany().HasForeignKey(x => x.UsuarioId);
        });

        modelBuilder.Entity<MensagemPrivada>(e =>
        {
            e.ToTable("mensagens_privadas");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.AulaId, x.AlunoId, x.EnviadaEm });
            e.HasOne(x => x.Aula).WithMany(a => a.Mensagens).HasForeignKey(x => x.AulaId);
            e.HasOne(x => x.Aluno).WithMany().HasForeignKey(x => x.AlunoId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Remetente).WithMany().HasForeignKey(x => x.RemetenteId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
