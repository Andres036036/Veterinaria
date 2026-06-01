CREATE DATABASE ModeloVeterinariaSanMartin;
GO

USE ModeloVeterinariaSanMartin;
GO

CREATE TABLE Persona(
    DocPersona INT PRIMARY KEY,
    TipoDoc VARCHAR(20),
    Nombres VARCHAR(50),
    Apellidos VARCHAR(50),
    Email VARCHAR(45),
    Telefono VARCHAR(10),
    Usuario VARCHAR(45),
    Password VARCHAR(45)
);

CREATE TABLE Rol(
    idRol INT PRIMARY KEY,
    NombreRol VARCHAR(45)
);

CREATE TABLE Persona_Rol(
    Personas_DocPersona INT,
    Rol_idRol INT,

    PRIMARY KEY(Personas_DocPersona, Rol_idRol),

    FOREIGN KEY(Personas_DocPersona)
    REFERENCES Persona(DocPersona),

    FOREIGN KEY(Rol_idRol)
    REFERENCES Rol(idRol)
);


CREATE TABLE Mascota(
    idMascota INT PRIMARY KEY,
    NombreMascota VARCHAR(45),
    Especie VARCHAR(45),
    Raza VARCHAR(45),
    FechaNacimiento DATETIME,
    Dueño INT,

    FOREIGN KEY (Dueño)
    REFERENCES Persona(DocPersona)
);

CREATE TABLE Historia_Clinica(
    IdHistoria_Clinica INT PRIMARY KEY,
    Mascota INT,

    FOREIGN KEY(Mascota)
    REFERENCES Mascota(idMascota)
);

CREATE TABLE Cita(
    IdCita INT PRIMARY KEY,
    Fecha_Hora DATETIME,
    Motivo VARCHAR(45),
    Estado VARCHAR(45),
    Mascota INT,
    Veterinario INT,

    FOREIGN KEY(Mascota)
    REFERENCES Mascota(idMascota),

    FOREIGN KEY(Veterinario)
    REFERENCES Persona(DocPersona)
);

CREATE TABLE Detalle_Historia_Clinica(
    IdDetalle INT PRIMARY KEY,
    Fecha DATETIME,
    Diagnostico VARCHAR(45),
    Tratamiento VARCHAR(100),
    HistoriaClinica INT,
    Veterinario INT,
    Cita INT,

    FOREIGN KEY(HistoriaClinica) REFERENCES Historia_Clinica(IdHistoria_Clinica),

    FOREIGN KEY(Veterinario) REFERENCES Persona(DocPersona),

    FOREIGN KEY(Cita)
    REFERENCES Cita(IdCita)
);