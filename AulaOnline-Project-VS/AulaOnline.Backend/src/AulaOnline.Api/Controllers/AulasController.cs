using System.Security.Claims;
using AulaOnline.Application.DTOs;
using AulaOnline.Application.Interfaces;
using AulaOnline.Domain.Entities;
using AulaOnline.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AulaOnline.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AulasController(AppDbContext db, ILiveKitService liveKitService, IConfiguration config) : ControllerBase
{
    [HttpPost("{aulaId:guid}/entrar")]
    public async Task<ActionResult<EntrarAulaResponse>> Entrar(Guid aulaId)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var nome = User.FindFirstValue(ClaimTypes.Name) ?? "Usuário";
        var isProfessor = User.IsInRole("Professor");

        var aula = await db.Aulas.FindAsync(aulaId);
        if (aula is null) return NotFound("Aula não encontrada.");

        var participante = await db.AulaParticipantes
            .FirstOrDefaultAsync(p => p.AulaId == aulaId && p.UsuarioId == userId);

        if (participante is null)
        {
            participante = new AulaParticipante
            {
                AulaId = aulaId,
                UsuarioId = userId,
                MicHabilitado = isProfessor,
                CameraHabilitada = isProfessor,
                EntrouEm = DateTime.UtcNow
            };
            db.AulaParticipantes.Add(participante);
            await db.SaveChangesAsync();
        }

        var token = isProfessor
            ? liveKitService.GerarTokenProfessor(aula.LiveKitRoomName, userId.ToString(), nome)
            : liveKitService.GerarTokenAluno(aula.LiveKitRoomName, userId.ToString(), nome);

        return Ok(new EntrarAulaResponse(
            aula.Id,
            aula.LiveKitRoomName,
            config["LiveKit:Url"] ?? "ws://localhost:7880",
            token,
            isProfessor,
            participante.MicHabilitado,
            participante.CameraHabilitada
        ));
    }
}
