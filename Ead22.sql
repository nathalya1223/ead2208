CREATE DATABASE CinemaDB;
GO

USE CinemaDB;
GO

CREATE TABLE Filmes (
    IdFilme INT IDENTITY(1,1) PRIMARY KEY,
    Titulo VARCHAR(255) NOT NULL,
    Genero VARCHAR(100) NOT NULL,
    Ano INT NOT NULL
);

CREATE TABLE Sessoes (
    IdSessao INT IDENTITY(1,1) PRIMARY KEY,
    IdFilme INT NOT NULL,
    Data DATE NOT NULL,
    Hora TIME NOT NULL,
    CONSTRAINT FK_Sessoes_Filmes FOREIGN KEY (IdFilme) 
        REFERENCES Filmes(IdFilme) ON DELETE CASCADE
);