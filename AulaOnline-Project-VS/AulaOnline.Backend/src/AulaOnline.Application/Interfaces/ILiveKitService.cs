namespace AulaOnline.Application.Interfaces;

public interface ILiveKitService
{
    string GerarTokenProfessor(string roomName, string identity, string name);
    string GerarTokenAluno(string roomName, string identity, string name);
    Task AlterarEstadoTrackAsync(string roomName, string identity, string trackType, bool muted);
}
