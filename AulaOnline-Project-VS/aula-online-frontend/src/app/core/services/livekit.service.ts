import { Injectable } from '@angular/core';
import { Room, RoomEvent, RemoteParticipant } from 'livekit-client';

@Injectable({ providedIn: 'root' })
export class LiveKitService {
  private room?: Room;

  async conectar(url: string, token: string, isProfessor: boolean): Promise<Room> {
    this.room = new Room({
      adaptiveStream: true,
      dynacast: true
    });

    await this.room.connect(url, token, {
      // Professor assina todos; Aluno só assina manualmente o professor
      autoSubscribe: isProfessor
    });

    return this.room;
  }

  async definirMicrofone(habilitado: boolean): Promise<void> {
    if (!this.room) return;
    await this.room.localParticipant.setMicrophoneEnabled(habilitado);
  }

  async definirCamera(habilitada: boolean): Promise<void> {
    if (!this.room) return;
    await this.room.localParticipant.setCameraEnabled(habilitada);
  }

  async desconectar(): Promise<void> {
    await this.room?.disconnect();
  }
}
