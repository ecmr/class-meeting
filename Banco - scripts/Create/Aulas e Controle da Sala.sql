CREATE TABLE aulas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    turma_id UUID NOT NULL REFERENCES turmas(id) ON DELETE CASCADE,
    titulo VARCHAR(200) NOT NULL,
    -- Nome único da sala no LiveKit (ex: "aula_{id}")
    livekit_room_name VARCHAR(100) UNIQUE NOT NULL,
    status VARCHAR(20) NOT NULL DEFAULT 'Agendada' 
        CHECK (status IN ('Agendada', 'AoVivo', 'Encerrada')),
    inicio_previsto TIMESTAMPTZ,
    iniciada_em TIMESTAMPTZ,
    encerrada_em TIMESTAMPTZ
);

-- Controla a presença e as permissões de câmera/microfone de cada aluno na aula
CREATE TABLE aula_participantes (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    aula_id UUID NOT NULL REFERENCES aulas(id) ON DELETE CASCADE,
    usuario_id UUID NOT NULL REFERENCES usuarios(id) ON DELETE CASCADE,
    
    -- Estado atual controlado pelo professor
    mic_habilitado BOOLEAN NOT NULL DEFAULT FALSE,
    camera_habilitada BOOLEAN NOT NULL DEFAULT FALSE,
    
    -- Registro de presença
    entrou_em TIMESTAMPTZ,
    saiu_em TIMESTAMPTZ,
    UNIQUE (aula_id, usuario_id)
);