// ATIVIDADES

// 1.

// CREATE TABLE Alunos (
//     IdAluno INT PRIMARY KEY IDENTITY(1,1),
//     Nome VARCHAR(255) NOT NULL,
//     DataNascimento DATE
// );

// CREATE TABLE Notas (
//     IdNota INT PRIMARY KEY IDENTITY(1,1),
//     IdAluno INT,
//     Disciplina VARCHAR(100),
//     Nota DECIMAL(5,2),
//     FOREIGN KEY (IdAluno) REFERENCES Alunos(IdAluno)
// );

// INSERT INTO Alunos (Nome, DataNascimento) VALUES
// ('João Silva', '2005-03-15'),
// ('Maria Oliveira', '2006-07-22'),
// ('Pedro Santos', '2005-11-10'),
// ('Ana Souza', '2007-01-05');

// INSERT INTO Notas (IdAluno, Disciplina, Nota) VALUES
// (1, 'Matemática', 8.5),
// (2, 'Português', 7.0),
// (3, 'História', 6.5),
// (4, 'Geografia', 9.0);

// SELECT 
//     A.Nome,
//     N.Disciplina,
//     N.Nota
// FROM Alunos A
// LEFT JOIN Notas N 
// ON A.IdAluno = N.IdAluno;

// SELECT 
//     Disciplina,
//     AVG(Nota) AS Media
// FROM Notas
// GROUP BY Disciplina;

// SELECT 
//     A.Nome,
//     AVG(N.Nota) AS Media
// FROM Alunos A
// JOIN Notas N 
// ON A.IdAluno = N.IdAluno
// GROUP BY A.Nome
// HAVING AVG(N.Nota) > 7;

// SELECT 
//     A.Nome
// FROM Alunos A
// LEFT JOIN Notas N 
// ON A.IdAluno = N.IdAluno
// WHERE N.IdAluno IS NULL;

// 2.
// CREATE TABLE Filmes (
//     IdFilme INT PRIMARY KEY IDENTITY(1,1),
//     Titulo VARCHAR(255) NOT NULL,
//     Genero VARCHAR(100),
//     Ano INT
// );

// CREATE TABLE Sessoes (
//     IdSessao INT PRIMARY KEY IDENTITY(1,1),
//     IdFilme INT,
//     Data DATE,
//     Hora TIME,
//     FOREIGN KEY (IdFilme) REFERENCES Filmes(IdFilme)
// );

// INSERT INTO Filmes (Titulo, Genero, Ano) VALUES
// ('Vingadores: Ultimato', 'Ação', 2019),
// ('Homem-Aranha: Sem Volta', 'Ação', 2021),
// ('Toy Story 4', 'Animação', 2019),
// ('Batman', 'Ação', 2022);

// INSERT INTO Sessoes (IdFilme, Data, Hora) VALUES
// (1, '2026-04-10', '18:00'),
// (2, '2026-04-11', '20:00'),
// (3, '2026-04-12', '16:00'),
// (4, '2026-04-13', '21:00'),
// (2, '2026-04-14', '19:00');

// SELECT *
// FROM Filmes
// WHERE Genero = 'Ação';

// SELECT 
//     S.*
// FROM Sessoes S
// JOIN Filmes F 
// ON S.IdFilme = F.IdFilme
// WHERE F.Ano > 2020;

// SELECT 
//     F.Titulo,
//     COUNT(S.IdSessao) AS TotalSessoes
// FROM Filmes F
// LEFT JOIN Sessoes S 
// ON F.IdFilme = S.IdFilme
// GROUP BY F.Titulo;

// SELECT 
//     F.Titulo,
//     S.Data
// FROM Sessoes S
// JOIN Filmes F 
// ON S.IdFilme = F.IdFilme;

// 3.
// CREATE TABLE Pacientes (
//     IdPaciente INT PRIMARY KEY IDENTITY(1,1),
//     Nome VARCHAR(255) NOT NULL,
//     DataNascimento DATE
// );

// CREATE TABLE Consultas (
//     IdConsulta INT PRIMARY KEY IDENTITY(1,1),
//     IdPaciente INT,
//     DataConsulta DATE,
//     Medico VARCHAR(255),
//     FOREIGN KEY (IdPaciente) REFERENCES Pacientes(IdPaciente)
// );

// INSERT INTO Pacientes (Nome, DataNascimento) VALUES
// ('Carlos Silva', '1980-05-10'),
// ('Fernanda Souza', '1995-09-22'),
// ('João Pereira', '1975-03-15'),
// ('Mariana Lima', '2000-12-01');

// INSERT INTO Consultas (IdPaciente, DataConsulta, Medico) VALUES
// (1, '2026-04-01', 'Dr. João'),
// (2, '2026-04-01', 'Dra. Ana'),
// (1, '2026-04-02', 'Dr. João'),
// (3, '2026-04-03', 'Dr. Pedro');

// SELECT 
//     P.Nome,
//     C.Medico,
//     C.DataConsulta
// FROM Pacientes P
// JOIN Consultas C 
// ON P.IdPaciente = C.IdPaciente
// WHERE C.Medico = 'Dr. João';

// SELECT 
//     DataConsulta,
//     COUNT(*) AS TotalConsultas
// FROM Consultas
// GROUP BY DataConsulta;

// SELECT 
//     P.Nome
// FROM Pacientes P
// LEFT JOIN Consultas C 
// ON P.IdPaciente = C.IdPaciente
// WHERE C.IdPaciente IS NULL;

// SELECT TOP 1 
//     Nome,
//     DataNascimento
// FROM Pacientes
// ORDER BY DataNascimento ASC;


// 4.
// CREATE TABLE Motoristas (
//     IdMotorista INT PRIMARY KEY IDENTITY(1,1),
//     Nome VARCHAR(255) NOT NULL,
//     CNH VARCHAR(50)
// );

// CREATE TABLE Viagens (
//     IdViagem INT PRIMARY KEY IDENTITY(1,1),
//     IdMotorista INT,
//     Origem VARCHAR(255),
//     Destino VARCHAR(255),
//     Data DATE,
//     DistanciaKm DECIMAL(10,2),
//     FOREIGN KEY (IdMotorista) REFERENCES Motoristas(IdMotorista)
// );

// INSERT INTO Motoristas (Nome, CNH) VALUES
// ('Carlos Mendes', '123456789'),
// ('Juliana Rocha', '987654321'),
// ('Bruno Alves', '456123789'),
// ('Fernanda Lima', '321654987');

// INSERT INTO Viagens (IdMotorista, Origem, Destino, Data, DistanciaKm) VALUES
// (1, 'São Paulo', 'Rio de Janeiro', '2026-04-01', 430),
// (2, 'Porto Alegre', 'Curitiba', '2026-04-02', 710),
// (1, 'Belo Horizonte', 'Brasília', '2026-04-03', 740),
// (3, 'Salvador', 'Recife', '2026-04-04', 800);

// SELECT 
//     M.Nome,
//     V.Origem,
//     V.Destino,
//     V.Data,
//     V.DistanciaKm
// FROM Motoristas M
// JOIN Viagens V 
// ON M.IdMotorista = V.IdMotorista
// WHERE M.Nome = 'Carlos Mendes';

// SELECT 
//     M.Nome,
//     SUM(V.DistanciaKm) AS DistanciaTotal
// FROM Motoristas M
// JOIN Viagens V 
// ON M.IdMotorista = V.IdMotorista
// GROUP BY M.Nome;

// SELECT 
//     Origem,
//     Destino,
//     DistanciaKm
// FROM Viagens
// WHERE DistanciaKm > 500;

// SELECT 
//     M.Nome
// FROM Motoristas M
// LEFT JOIN Viagens V 
// ON M.IdMotorista = V.IdMotorista
// WHERE V.IdMotorista IS NULL;

// 5.

// CREATE TABLE Albuns (
//     IdAlbum INT PRIMARY KEY IDENTITY(1,1),
//     Nome VARCHAR(255) NOT NULL,
//     Artista VARCHAR(255),
//     AnoLancamento INT
// );

// CREATE TABLE Musicas (
//     IdMusica INT PRIMARY KEY IDENTITY(1,1),
//     IdAlbum INT,
//     Titulo VARCHAR(255),
//     DuracaoSegundos INT,
//     FOREIGN KEY (IdAlbum) REFERENCES Albuns(IdAlbum)
// );

// INSERT INTO Albuns (Nome, Artista, AnoLancamento) VALUES
// ('Divide', 'Ed Sheeran', 2017),
// ('Thriller', 'Michael Jackson', 1982),
// ('Future Nostalgia', 'Dua Lipa', 2020),
// ('Back in Black', 'AC/DC', 1980);

// INSERT INTO Musicas (IdAlbum, Titulo, DuracaoSegundos) VALUES
// (1, 'Shape of You', 233),
// (1, 'Perfect', 263),
// (2, 'Billie Jean', 294),
// (2, 'Thriller', 358),
// (3, 'Don’t Start Now', 183),
// (4, 'Hells Bells', 312);

// SELECT 
//     M.Titulo,
//     M.DuracaoSegundos
// FROM Musicas M
// WHERE M.IdAlbum = 1;

// SELECT 
//     M.Titulo,
//     M.DuracaoSegundos
// FROM Musicas M
// JOIN Albuns A 
// ON M.IdAlbum = A.IdAlbum
// WHERE A.Nome = 'Divide';

// SELECT 
//     A.Artista,
//     COUNT(M.IdMusica) AS TotalMusicas
// FROM Albuns A
// JOIN Musicas M 
// ON A.IdAlbum = M.IdAlbum
// GROUP BY A.Artista;

// SELECT TOP 1
//     A.Nome,
//     SUM(M.DuracaoSegundos) AS DuracaoTotal
// FROM Albuns A
// JOIN Musicas M 
// ON A.IdAlbum = M.IdAlbum
// GROUP BY A.Nome
// ORDER BY DuracaoTotal DESC;

// SELECT 
//     Titulo,
//     DuracaoSegundos
// FROM Musicas
// WHERE DuracaoSegundos > 300;
