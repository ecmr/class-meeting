import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr';

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private hubConnection?: signalR.HubConnection;

  async iniciar(hubUrl: string, jwtToken: string, aulaId: string): Promise<void> {
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(hubUrl, { accessTokenFactory: () => jwtToken })
      .withAutomaticReconnect()
      .build();

    await this.hubConnection.start();
    await this.hubConnection.invoke('EntrarNaSala', aulaId);
  }

  onMicrofoneAlterado(callback: (habilitado: boolean) => void): void {
    this.hubConnection?.on('MicrofoneAlterado', callback);
  }

  onCameraAlterada(callback: (habilitada: boolean) => void): void {
    this.hubConnection?.on('CameraAlterada', callback);
  }

  onNovaMensagemPrivada(callback: (msg: any) => void): void {
    this.hubConnection?.on('NovaMensagemPrivada', callback);
  }

  async alterarMicrofoneAluno(aulaId: string, alunoId: string, habilitado: boolean): Promise<void> {
    await this.hubConnection?.invoke('AlterarMicrofoneAluno', aulaId, alunoId, habilitado);
  }

  async alterarCameraAluno(aulaId: string, alunoId: string, habilitada: boolean): Promise<void> {
    await this.hubConnection?.invoke('AlterarCameraAluno', aulaId, alunoId, habilitada);
  }

  async enviarMensagemPrivada(aulaId: string, alunoId: string, conteudo: string): Promise<void> {
    await this.hubConnection?.invoke('EnviarMensagemPrivada', aulaId, alunoId, conteudo);
  }
}
