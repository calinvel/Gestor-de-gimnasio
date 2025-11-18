CREATE DATABASE DB_KJCGym;
GO

USE DB_KJCGym;
GO

--Hacer su usuario en SQL Server y darle permisos necesarios antes de correr este script
--Credenciales; Database=DB_KJCGym; User Id=estudiantepoec; Password=ITCA321;

--Table: Usuario
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(100) NOT NULL UNIQUE,
    ContrasenaHash NVARCHAR(256) NOT NULL,
    Rol NVARCHAR(50) NOT NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Estado BIT DEFAULT 1
);

-- Insertar este dato de prueba
INSERT INTO Usuario (NombreCompleto, Correo, ContrasenaHash, Rol)
VALUES ('Kevin Miranda', 'kevin@test.com', '9d4e1e23bd5b727046a9e3b4b7db57bd8d6ee684', 'Gerente');

--Poner más tablas e inserciones según sea necesario para ir actualizando la base de datos
--Falta agregar las tablas de Cliente, Empleado, Sucursal y otras relacionadas al gimnasio que se requieran
--Si se refencian tablas porfavor comentar las llaves foraneas para evitar errores al correr el script por primera vez


--codigo base de datos carlos script 

CREATE DATABASE DB_KJCGym;
GO

USE DB_KJCGym;
GO

--Hacer su usuario en SQL Server y darle permisos necesarios antes de correr este script
--Credenciales; Database=DB_KJCGym; User Id=estudiantepoec; Password=ITCA321;

--Table: Usuario
CREATE TABLE Usuario (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(100) NOT NULL UNIQUE,
    ContrasenaHash NVARCHAR(256) NOT NULL,
    Rol NVARCHAR(50) NOT NULL,
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Estado BIT DEFAULT 1
);

-- Insertar este dato de prueba
INSERT INTO Usuario (NombreCompleto, Correo, ContrasenaHash, Rol)
VALUES ('Kevin Miranda', 'kevin@test.com', '9d4e1e23bd5b727046a9e3b4b7db57bd8d6ee684', 'Gerente');

--Poner más tablas e inserciones según sea necesario para ir actualizando la base de datos
--Falta agregar las tablas de Cliente, Empleado, Sucursal y otras relacionadas al gimnasio que se requieran
--Si se refencian tablas porfavor comentar las llaves foraneas para evitar errores al correr el script por primera vez

SELECT 
    IdUsuario,
    NombreCompleto,
    Correo,
    ContrasenaHash, -- Aquí verás la contraseña cifrada (hash)
    Rol,
    FechaRegistro,
    Estado
FROM 
    Usuario;


	-- Usar la base de datos correcta
USE DB_KJCGym;
GO

-- Crear la tabla para almacenar la información de los Clientes/Socios
CREATE TABLE Cliente (
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) UNIQUE NOT NULL, -- El correo debe ser único
    Edad INT NOT NULL,
    Genero VARCHAR(10) NOT NULL, -- Ej: 'Masculino', 'Femenino', 'Otro'
    Peso DECIMAL(5, 2) NOT NULL, -- Peso en Kg (Ej: 75.50)
    EstaturaCm INT NOT NULL, -- Estatura en centímetros (Ej: 175)
    Sucursal VARCHAR(50) NOT NULL, -- Sucursal de pertenencia
    FechaRegistro DATETIME DEFAULT GETDATE(),
    Estado BIT DEFAULT 1 -- 1: Activo, 0: Inactivo/Baja
);
GO

-- Opcional: Verifica que la tabla se haya creado
SELECT * FROM Cliente;


-- Usar la base de datos correcta
USE DB_KJCGym;
GO

-- Agregar la columna PlanMembresia a la tabla Cliente
ALTER TABLE Cliente
ADD PlanMembresia VARCHAR(50) DEFAULT 'Ninguno';
GO

-- Agregar la columna CostoPlan para guardar el precio
ALTER TABLE Cliente
ADD CostoPlan DECIMAL(5, 2) DEFAULT 0.00;
GO

-- Opcional: Verifica la nueva estructura
SELECT 
    IdCliente, 
    NombreCompleto, 
    PlanMembresia, 
    CostoPlan 
FROM Cliente;



-- Usar la base de datos correcta
USE DB_KJCGym;
GO

-- Crear la tabla para almacenar la información de los Empleados
CREATE TABLE Empleado (
    IdEmpleado INT IDENTITY(1,1) PRIMARY KEY,
    NombreCompleto VARCHAR(100) NOT NULL,
    Correo VARCHAR(100) UNIQUE NOT NULL, 
    Telefono VARCHAR(15),
    Cargo VARCHAR(50) NOT NULL, -- (Ej: Gerente General, Coach, Limpieza)
    Sucursal VARCHAR(50) NOT NULL,
    FechaContratacion DATETIME DEFAULT GETDATE(),
    -- Información de gestión para el gerente:
    Estado VARCHAR(20) DEFAULT 'Activo', -- Activo / Inactivo / Suspendido
    Disponibilidad BIT DEFAULT 1 -- 1: En turno/Trabajando, 0: Descansando/Libre
);
GO

-- Insertar algunos datos de prueba (usarás el hash para el login, pero estos son registros de Empleado)
INSERT INTO Empleado (NombreCompleto, Correo, Telefono, Cargo, Sucursal, Disponibilidad)
VALUES 
    ('Ana Gutiérrez', 'ana.guti@kjc.com', '78901234', 'Gerente General', 'San Salvador Metro Centro', 1),
    ('Luis Martínez', 'luis.mart@kjc.com', '65432109', 'Coach', 'Santa Tecla Las Ramblas', 0),
    ('María Elena', 'maria.el@kjc.com', '77778888', 'Personal Limpieza', 'La Constitución Mejicanos', 1);

-- Opcional: Verifica que la tabla se haya creado
SELECT * FROM Empleado;