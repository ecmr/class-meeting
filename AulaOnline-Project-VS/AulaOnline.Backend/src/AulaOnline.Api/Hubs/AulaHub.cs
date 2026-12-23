using AulaOnline.Application.Interfaces;
using AulaOnline.Domain.Entities;
using AulaOnline.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AulaOnline.Api.Hubs;

[Authorize]
public class AulaHub(AppDbContext db, ILiveKitService liveKitService) : Hub
{
    private static string GrupoAluno(Guid aulaId, Guid alunoId) => $"aula_{aulaId}_aluno_{alunoId}";
    private static string GrupoProfessor(Guid aulaId) => $"aula_{aulaId}_professor";

    public async Task EntrarNaSala(Guid aulaId)
    {
        var userId = Guid.Parse(Context.UserIdentifier!);
        var isProfessor = Context.User?.IsInRole("Professor") == true;

        if (isProfessor)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GrupoProfessor(aulaId));
        }
        else
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GrupoAluno(aulaId, userId));
        }
    }

    [Authorize(Roles = "Professor")]
    public async Task AlterarMicrofoneAluno(Guid aulaId, Guid alunoId, bool habilitado)
    {
        var participante = await db.AulaParticipantes
            .Include(p => p.Aula)
            .FirstOrDefaultAsync(p => p.AulaId == aulaId && p.UsuarioId == alunoId);

        if (participante is null) return;

        participante.MicHabilitado = habilitado;
        await db.SaveChangesAsync();

        await liveKitService.AlterarEstadoTrackAsync(participante.Aula.LiveKitRoomName, alunoId.ToString(), "audio", !habilitado);
        await Clients.Group(GrupoAluno(aulaId, alunoId)).SendAsync("MicrofoneAlterado", habilitado);
    }

    [Authorize(Roles = "Professor")]
    public async Task AlterarCameraAluno(Guid aulaId, Guid alunoId, bool habilitada)
    {
        var participante = await db.AulaParticipantes
            .Include(p => p.Aula)
            .FirstOrDefaultAsync(p => p.AulaId == aulaId && p.UsuarioId == alunoId);

        if (participante is null) return;

        participante.CameraHabilitada = habilitada;
        await db.SaveChangesAsync();

        await liveKitService.AlterarEstadoTrackAsync(participante.Aula.LiveKitRoomName, alunoId.ToString(), "video", !habilitada);
        await Clients.Group(GrupoAluno(aulaId, alunoId)).SendAsync("CameraAlterada", habilitada);
    }

    public async Task EnviarMensagemPrivada(Guid aulaId, Guid alunoId, string conteudo)
    {
        var remetenteId = Guid.Parse(Context.UserIdentifier!);
        var msg = new MensagemPrivada
        {
            AulaId = aulaId,
            AlunoId = alunoId,
            RemetenteId = remetenteId,
            Conteudo = conteudo
        };

        db.MensagensPrivadas.Add(msg);
        await db.SaveChangesAsync();

        var payload = new
        {
            msg.Id,
            msg.AulaId,
            msg.AlunoId,
            msg.RemetenteId,
            msg.Conteudo,
            msg.EnviadaEm
        };

        // Envia apenas para o canal isolado do aluno e para o professor
        await Clients.Group(GrupoAluno(aulaId, alunoId)).SendAsync("NovaMensagemPrivada", payload);
        await Clients.Group(GrupoProfessor(aulaId)).SendAsync("NovaMensagemPrivada", payload);
    }
}
