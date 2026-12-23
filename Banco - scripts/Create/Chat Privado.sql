CREATE TABLE mensagens_privadas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    aula_id UUID NOT NULL REFERENCES aulas(id) ON DELETE CASCADE,
    -- Define de qual "canal privado" a mensagem faz parte
    aluno_id UUID NOT NULL REFERENCES usuarios(id), 
    remetente_id UUID NOT NULL REFERENCES usuarios(id),
    conteudo TEXT NOT NULL,
    lida BOOLEAN NOT NULL DEFAULT FALSE,
    enviada_em TIMESTAMPTZ DEFAULT NOW()
);

-- Índice para carregar rapidamente o histórico de um aluno específico
CREATE INDEX idx_mensagens_aula_aluno 
ON mensagens_privadas(aula_id, aluno_id, enviada_em);