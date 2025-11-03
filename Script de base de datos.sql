CREATE DATABASE UMGBusDB;
GO
USE UMGBusDB;
GO

-- Tabla de Unidades
CREATE TABLE Unidades (
  IdUnidad INT PRIMARY KEY IDENTITY(1,1),
  Placa VARCHAR(20) NOT NULL,
  Marca VARCHAR(50),
  Modelo VARCHAR(50),
  Año INT,
  Capacidad INT,
  Estado VARCHAR(20),
  FechaAdquisicion DATE
);

-- Tabla de Conductores
CREATE TABLE Conductores (
  IdConductor INT PRIMARY KEY IDENTITY(1,1),
  NombreCompleto VARCHAR(100),
  DPI VARCHAR(20),
  Licencia VARCHAR(20),
  Telefono VARCHAR(20),
  Direccion VARCHAR(100),
  FechaIngreso DATE,
  Estado VARCHAR(20)
);

-- Tabla de Rutas
CREATE TABLE Rutas (
  IdRuta INT PRIMARY KEY IDENTITY(1,1),
  Origen VARCHAR(50),
  Destino VARCHAR(50),
  TiempoEstimado INT
);

-- Tabla de Paradas
CREATE TABLE Paradas (
  IdParada INT PRIMARY KEY IDENTITY(1,1),
  IdRuta INT FOREIGN KEY REFERENCES Rutas(IdRuta),
  NombreParada VARCHAR(50)
);

-- Tabla de Tarifas
CREATE TABLE Tarifas (
  IdTarifa INT PRIMARY KEY IDENTITY(1,1),
  TipoPasajero VARCHAR(20),
  Precio DECIMAL(5,2)
);

-- Tabla de Horarios
CREATE TABLE Horarios (
  IdHorario INT PRIMARY KEY IDENTITY(1,1),
  IdRuta INT FOREIGN KEY REFERENCES Rutas(IdRuta),
  HoraSalida TIME,
  HoraLlegada TIME
);

-- Tabla de Viajes
CREATE TABLE Viajes (
  IdViaje INT PRIMARY KEY IDENTITY(1,1),
  IdUnidad INT FOREIGN KEY REFERENCES Unidades(IdUnidad),
  IdConductor INT FOREIGN KEY REFERENCES Conductores(IdConductor),
  IdRuta INT FOREIGN KEY REFERENCES Rutas(IdRuta),
  Fecha DATE,
  Estado VARCHAR(20)
);

-- Tabla de Boletos
CREATE TABLE Boletos (
  IdBoleto INT PRIMARY KEY IDENTITY(1,1),
  IdViaje INT FOREIGN KEY REFERENCES Viajes(IdViaje),
  NombrePasajero VARCHAR(100),
  FechaHora DATETIME,
  TarifaAplicada DECIMAL(5,2),
  Estado VARCHAR(20)
);

-- Tabla de Mantenimientos
CREATE TABLE Mantenimientos (
  IdMantenimiento INT PRIMARY KEY IDENTITY(1,1),
  IdUnidad INT FOREIGN KEY REFERENCES Unidades(IdUnidad),
  FechaServicio DATE,
  Tipo VARCHAR(50),
  Proveedor VARCHAR(100),
  Costo DECIMAL(10,2)
);

-- Tabla de Usuarios
CREATE TABLE Usuarios (
  IdUsuario INT PRIMARY KEY IDENTITY(1,1),
  Usuario VARCHAR(50),
  Clave VARCHAR(100),
  Rol VARCHAR(20)
);

-- Tabla de Bitácora
CREATE TABLE Bitacora (
  IdLog INT PRIMARY KEY IDENTITY(1,1),
  IdUsuario INT FOREIGN KEY REFERENCES Usuarios(IdUsuario),
  FechaHora DATETIME,
  Accion VARCHAR(100)
);

INSERT INTO Usuarios (Usuario, Clave, Rol)
VALUES ('admin', 'admin123', 'Administrador');

ALTER TABLE Bitacora ADD Tabla NVARCHAR(50);
ALTER TABLE Bitacora ADD Descripcion NVARCHAR(255);