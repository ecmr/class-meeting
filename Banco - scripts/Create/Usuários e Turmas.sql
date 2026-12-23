CREATE TABLE usuarios (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nome VARCHAR(150) NOT NULL,
    email VARCHAR(150) UNIQUE NOT NULL,
    senha_hash VARCHAR(255) NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('Professor', 'Aluno', 'Admin')),
    criado_em TIMESTAMPTZ DEFAULT NOW()
);

CREATE TABLE turmas (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    nome VARCHAR(150) NOT NULL,
    professor_id UUID NOT NULL REFERENCES usuarios(id),
    criado_em TIMESTAMPTZ DEFAULT NOW()
);

-- Relaciona quais alunos fazem parte de qual turma
CREATE TABLE turmas_alunos (
    turma_id UUID NOT NULL REFERENCES turmas(id) ON DELETE CASCADE,
    aluno_id UUID NOT NULL REFERENCES usuarios(id) ON DELETE CASCADE,
    matriculado_em TIMESTAMPTZ DEFAULT NOW(),
    PRIMARY KEY (turma_id, aluno_id)
);