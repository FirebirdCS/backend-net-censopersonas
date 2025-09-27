USE master;

CREATE DATABASE APICenso;

USE APICenso;

CREATE TABLE Persona
(
    PersonaId	  INT  NOT NULL PRIMARY KEY,
    Nombre        VARCHAR(128)  NOT NULL,
	Edad		  INT NOT NULL,
	Sexo		  VARCHAR(128) NOT NULL,
	Localidad     VARCHAR(128) NOT NULL
);
GO

SELECT * FROM Persona