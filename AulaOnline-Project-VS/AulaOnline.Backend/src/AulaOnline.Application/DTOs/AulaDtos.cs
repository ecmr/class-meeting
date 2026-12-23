namespace AulaOnline.Application.DTOs;

public record LoginRequest(string Email, string Senha);
public record LoginResponse(string Token, Guid UsuarioId, string Nome, string Role);

public record EntrarAulaResponse(
    Guid AulaId,
    string RoomName,
    string LiveKitUrl,
    string LiveKitToken,
    bool IsProfessor,
    bool MicHabilitado,
    bool CameraHabilitada
);

public record MensagemDto(
    Guid Id,
    Guid AulaId,
    Guid AlunoId,
    Guid RemetenteId,
    string RemetenteNome,
    string Conteudo,
    DateTime EnviadaEm
);

public record ControleMidiaRequest(Guid AulaId, Guid AlunoId, bool Habilitado);
