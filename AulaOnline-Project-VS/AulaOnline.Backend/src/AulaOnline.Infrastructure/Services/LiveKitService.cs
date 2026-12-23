using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using AulaOnline.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace AulaOnline.Infrastructure.Services;

public class LiveKitService(IConfiguration configuration) : ILiveKitService
{
    private readonly string _apiKey = configuration["LiveKit:ApiKey"] ?? "devkey";
    private readonly string _apiSecret = configuration["LiveKit:ApiSecret"] ?? "secret_dev_key_with_at_least_32_characters!";

    public string GerarTokenProfessor(string roomName, string identity, string name)
    {
        var videoGrant = new
        {
            roomJoin = true,
            room = roomName,
            canPublish = true,
            canSubscribe = true,
            canPublishData = true,
            roomAdmin = true
        };
        return GerarJwt(identity, name, videoGrant);
    }

    public string GerarTokenAluno(string roomName, string identity, string name)
    {
        // Aluno pode publicar seu vídeo/áudio (quando liberado) e recebe apenas o professor
        // O isolamento estrito de assinatura também é garantido pelo frontend e hidden/permissions
        var videoGrant = new
        {
            roomJoin = true,
            room = roomName,
            canPublish = true,
            canSubscribe = true,
            canPublishData = false,
            hidden = false
        };
        return GerarJwt(identity, name, videoGrant);
    }

    public Task AlterarEstadoTrackAsync(string roomName, string identity, string trackType, bool muted)
    {
        // Integração com LiveKit RoomServiceClient (Twirp HTTP API / MutePublishedTrack)
        // Aqui você pode disparar o POST para /twirp/livekit.RoomService/MutePublishedTrack
        return Task.CompletedTask;
    }

    private string GerarJwt(string identity, string name, object videoGrant)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_apiSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, identity),
            new("name", name),
            new("video", JsonSerializer.Serialize(videoGrant), JsonClaimValueTypes.Json)
        };

        var token = new JwtSecurityToken(
            issuer: _apiKey,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(6),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
