-- ============================================================
-- BASE DE DATOS: TALLER DE INYECTORES
-- ============================================================
USE master;
GO
IF EXISTS (SELECT name FROM sys.databases WHERE name = 'TallerInyectoresDB')
    DROP DATABASE TallerInyectoresDB;
GO
CREATE DATABASE TallerInyectoresDB;
GO
USE TallerInyectoresDB;
GO

-- ============================================================
-- TABLAS
-- ============================================================
CREATE TABLE Rol (
    IdRol  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL
);
GO
CREATE TABLE Usuario (
    IdUsuario     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre        VARCHAR(100) NOT NULL,
    NombreUsuario VARCHAR(50)  NOT NULL UNIQUE,
    Clave         VARCHAR(256) NOT NULL,
    IdRol         INT NOT NULL,
    Activo        BIT DEFAULT 1,
    CONSTRAINT FK_Usuario_Rol FOREIGN KEY (IdRol) REFERENCES Rol(IdRol)
);
GO
CREATE TABLE Cliente (
    IdCliente     INT IDENTITY(1,1) PRIMARY KEY,
    Nombres       VARCHAR(100) NOT NULL,
    Apellidos     VARCHAR(100) NOT NULL,
    DNI           VARCHAR(15)  NOT NULL UNIQUE,
    Telefono      VARCHAR(20),
    Email         VARCHAR(100),
    FechaRegistro DATETIME DEFAULT GETDATE(),
	FotoUrl		  VARCHAR(300) NULL
);
GO
CREATE TABLE Mecanico (
    IdMecanico   INT IDENTITY(1,1) PRIMARY KEY,
    Nombres      VARCHAR(100) NOT NULL,
    Apellidos    VARCHAR(100) NOT NULL,
    Especialidad VARCHAR(100),
    Telefono     VARCHAR(20),
    Activo       BIT DEFAULT 1
);
GO
CREATE TABLE Inyector (
    IdInyector  INT IDENTITY(1,1) PRIMARY KEY,
    Modelo      VARCHAR(100) NOT NULL,
    Marca       VARCHAR(50),
    Descripcion VARCHAR(300),
    Activo      BIT DEFAULT 1
);
GO
CREATE TABLE Servicio (
    IdServicio  INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(100)  NOT NULL,
    Descripcion VARCHAR(300),
    PrecioBase  DECIMAL(10,2) NOT NULL,
    Activo      BIT DEFAULT 1
);
GO
CREATE TABLE Orden (
    IdOrden       INT IDENTITY(1,1) PRIMARY KEY,
    IdCliente     INT NOT NULL,
    IdMecanico    INT NOT NULL,
    FechaIngreso  DATETIME      DEFAULT GETDATE(),
    FechaSalida   DATETIME,
    Observaciones VARCHAR(500),
    Estado        VARCHAR(20)   DEFAULT 'Pendiente',
    Total         DECIMAL(10,2) DEFAULT 0,
    CONSTRAINT FK_Orden_Cliente  FOREIGN KEY (IdCliente)  REFERENCES Cliente(IdCliente),
    CONSTRAINT FK_Orden_Mecanico FOREIGN KEY (IdMecanico) REFERENCES Mecanico(IdMecanico),
    CONSTRAINT CHK_EstadoOrden   CHECK (Estado IN ('Pendiente','En Proceso','Terminado','Pagado'))
);
GO
CREATE TABLE DetalleInyector (
    IdDetalle  INT IDENTITY(1,1) PRIMARY KEY,
    IdOrden    INT NOT NULL,
    IdInyector INT NOT NULL,
    Cantidad   INT DEFAULT 4,
    CONSTRAINT FK_DetInj_Orden    FOREIGN KEY (IdOrden)    REFERENCES Orden(IdOrden),
    CONSTRAINT FK_DetInj_Inyector FOREIGN KEY (IdInyector) REFERENCES Inyector(IdInyector)
);
GO
CREATE TABLE DetalleServicio (
    IdDetalle      INT IDENTITY(1,1) PRIMARY KEY,
    IdOrden        INT NOT NULL,
    IdServicio     INT NOT NULL,
    Cantidad       INT           DEFAULT 1,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    Subtotal       AS (Cantidad * PrecioUnitario) PERSISTED,
    CONSTRAINT FK_DetServ_Orden    FOREIGN KEY (IdOrden)    REFERENCES Orden(IdOrden),
    CONSTRAINT FK_DetServ_Servicio FOREIGN KEY (IdServicio) REFERENCES Servicio(IdServicio)
);
GO
CREATE TABLE Recibo (
    IdRecibo     INT IDENTITY(1,1) PRIMARY KEY,
    IdOrden      INT NOT NULL UNIQUE,
    FechaPago    DATETIME      DEFAULT GETDATE(),
    Monto        DECIMAL(10,2) NOT NULL,
    MetodoPago   VARCHAR(20)   NOT NULL,
    NumOperacion VARCHAR(100),
    NumeroRecibo AS ('REC-' + RIGHT('0000' + CAST(IdRecibo AS VARCHAR), 4)) PERSISTED,
    CONSTRAINT FK_Recibo_Orden FOREIGN KEY (IdOrden)   REFERENCES Orden(IdOrden),
    CONSTRAINT CHK_MetodoPago  CHECK (MetodoPago IN ('Efectivo','Yape','Plin','Transferencia'))
);
GO

-- ============================================================
-- SP - ROL Y USUARIO
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarRoles AS
    SELECT * FROM Rol ORDER BY IdRol;
GO
CREATE OR ALTER PROCEDURE sp_ListarUsuarios AS
    SELECT u.*, r.Nombre AS NombreRol FROM Usuario u
    INNER JOIN Rol r ON u.IdRol=r.IdRol ORDER BY u.Nombre;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerUsuarioPorId @IdUsuario INT AS
    SELECT u.*, r.Nombre AS NombreRol FROM Usuario u
    INNER JOIN Rol r ON u.IdRol=r.IdRol WHERE u.IdUsuario=@IdUsuario;
GO
CREATE OR ALTER PROCEDURE sp_Login @NombreUsuario VARCHAR(50), @Clave VARCHAR(256) AS
    SELECT u.*, r.Nombre AS NombreRol FROM Usuario u
    INNER JOIN Rol r ON u.IdRol=r.IdRol
    WHERE u.NombreUsuario=@NombreUsuario AND u.Clave=@Clave AND u.Activo=1;
GO
CREATE OR ALTER PROCEDURE sp_InsertarUsuario
    @Nombre VARCHAR(100), @NombreUsuario VARCHAR(50), @Clave VARCHAR(256), @IdRol INT AS
    INSERT INTO Usuario (Nombre,NombreUsuario,Clave,IdRol)
    VALUES (@Nombre,@NombreUsuario,@Clave,@IdRol);
GO
CREATE OR ALTER PROCEDURE sp_ActualizarUsuario
    @IdUsuario INT, @Nombre VARCHAR(100), @NombreUsuario VARCHAR(50),
    @IdRol INT, @Activo BIT AS
    UPDATE Usuario SET Nombre=@Nombre,NombreUsuario=@NombreUsuario,
    IdRol=@IdRol,Activo=@Activo WHERE IdUsuario=@IdUsuario;
GO
CREATE OR ALTER PROCEDURE sp_CambiarClave @IdUsuario INT, @NuevaClave VARCHAR(256) AS
    UPDATE Usuario SET Clave=@NuevaClave WHERE IdUsuario=@IdUsuario;
GO
CREATE OR ALTER PROCEDURE sp_EliminarUsuario @IdUsuario INT AS
    DELETE FROM Usuario WHERE IdUsuario=@IdUsuario;
GO

-- ============================================================
-- SP - CLIENTE
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarClientes AS
    SELECT * FROM Cliente ORDER BY Apellidos, Nombres;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerClientePorId @IdCliente INT AS
    SELECT * FROM Cliente WHERE IdCliente=@IdCliente;
GO
--CREATE OR ALTER PROCEDURE sp_InsertarCliente
--    @Nombres VARCHAR(100), @Apellidos VARCHAR(100), @DNI VARCHAR(15),
--    @Telefono VARCHAR(20), @Email VARCHAR(100) AS
--    INSERT INTO Cliente (Nombres,Apellidos,DNI,Telefono,Email)
--    VALUES (@Nombres,@Apellidos,@DNI,@Telefono,@Email);
--GO
CREATE OR ALTER PROCEDURE sp_InsertarCliente
    @Nombres   VARCHAR(100),
    @Apellidos VARCHAR(100),
    @DNI       VARCHAR(15),
    @Telefono  VARCHAR(20)  = NULL,
    @Email     VARCHAR(100) = NULL,
    @FotoUrl   VARCHAR(300) = NULL
AS
BEGIN
    INSERT INTO Cliente (Nombres, Apellidos, DNI, Telefono, Email, FotoUrl)
    VALUES (@Nombres, @Apellidos, @DNI, @Telefono, @Email, @FotoUrl);
END;
GO
--CREATE OR ALTER PROCEDURE sp_ActualizarCliente
--    @IdCliente INT, @Nombres VARCHAR(100), @Apellidos VARCHAR(100),
--    @DNI VARCHAR(15), @Telefono VARCHAR(20), @Email VARCHAR(100) AS
--    UPDATE Cliente SET Nombres=@Nombres,Apellidos=@Apellidos,DNI=@DNI,
--    Telefono=@Telefono,Email=@Email WHERE IdCliente=@IdCliente;
--GO
CREATE OR ALTER PROCEDURE sp_ActualizarCliente
    @IdCliente INT,
    @Nombres   VARCHAR(100),
    @Apellidos VARCHAR(100),
    @DNI       VARCHAR(15),
    @Telefono  VARCHAR(20)  = NULL,
    @Email     VARCHAR(100) = NULL,
    @FotoUrl   VARCHAR(300) = NULL
AS
BEGIN
    UPDATE Cliente
    SET Nombres   = @Nombres,
        Apellidos = @Apellidos,
        DNI       = @DNI,
        Telefono  = @Telefono,
        Email     = @Email,
        FotoUrl   = ISNULL(@FotoUrl, FotoUrl)  -- si viene NULL conserva la foto actual
    WHERE IdCliente = @IdCliente;
END;
GO
CREATE OR ALTER PROCEDURE sp_EliminarCliente @IdCliente INT AS
    DELETE FROM Cliente WHERE IdCliente=@IdCliente;
GO

-- ============================================================
-- SP - MECANICO
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarMecanicos AS
    SELECT * FROM Mecanico ORDER BY Apellidos;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerMecanicoPorId @IdMecanico INT AS
    SELECT * FROM Mecanico WHERE IdMecanico=@IdMecanico;
GO
CREATE OR ALTER PROCEDURE sp_InsertarMecanico
    @Nombres VARCHAR(100), @Apellidos VARCHAR(100),
    @Especialidad VARCHAR(100), @Telefono VARCHAR(20) AS
    INSERT INTO Mecanico (Nombres,Apellidos,Especialidad,Telefono)
    VALUES (@Nombres,@Apellidos,@Especialidad,@Telefono);
GO
CREATE OR ALTER PROCEDURE sp_ActualizarMecanico
    @IdMecanico INT, @Nombres VARCHAR(100), @Apellidos VARCHAR(100),
    @Especialidad VARCHAR(100), @Telefono VARCHAR(20), @Activo BIT AS
    UPDATE Mecanico SET Nombres=@Nombres,Apellidos=@Apellidos,
    Especialidad=@Especialidad,Telefono=@Telefono,Activo=@Activo
    WHERE IdMecanico=@IdMecanico;
GO
CREATE OR ALTER PROCEDURE sp_EliminarMecanico @IdMecanico INT AS
    DELETE FROM Mecanico WHERE IdMecanico=@IdMecanico;
GO

-- ============================================================
-- SP - INYECTOR
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarInyectores AS
    SELECT * FROM Inyector ORDER BY Marca, Modelo;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerInyectorPorId @IdInyector INT AS
    SELECT * FROM Inyector WHERE IdInyector=@IdInyector;
GO
CREATE OR ALTER PROCEDURE sp_InsertarInyector
    @Modelo VARCHAR(100), @Marca VARCHAR(50), @Descripcion VARCHAR(300) AS
    INSERT INTO Inyector (Modelo,Marca,Descripcion)
    VALUES (@Modelo,@Marca,@Descripcion);
GO
CREATE OR ALTER PROCEDURE sp_ActualizarInyector
    @IdInyector INT, @Modelo VARCHAR(100), @Marca VARCHAR(50),
    @Descripcion VARCHAR(300), @Activo BIT AS
    UPDATE Inyector SET Modelo=@Modelo,Marca=@Marca,
    Descripcion=@Descripcion,Activo=@Activo WHERE IdInyector=@IdInyector;
GO
CREATE OR ALTER PROCEDURE sp_EliminarInyector @IdInyector INT AS
    DELETE FROM Inyector WHERE IdInyector=@IdInyector;
GO

-- ============================================================
-- SP - SERVICIO
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarServicios AS
    SELECT * FROM Servicio ORDER BY Nombre;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerServicioPorId @IdServicio INT AS
    SELECT * FROM Servicio WHERE IdServicio=@IdServicio;
GO
CREATE OR ALTER PROCEDURE sp_InsertarServicio
    @Nombre VARCHAR(100), @Descripcion VARCHAR(300), @PrecioBase DECIMAL(10,2) AS
    INSERT INTO Servicio (Nombre,Descripcion,PrecioBase)
    VALUES (@Nombre,@Descripcion,@PrecioBase);
GO
CREATE OR ALTER PROCEDURE sp_ActualizarServicio
    @IdServicio INT, @Nombre VARCHAR(100), @Descripcion VARCHAR(300),
    @PrecioBase DECIMAL(10,2), @Activo BIT AS
    UPDATE Servicio SET Nombre=@Nombre,Descripcion=@Descripcion,
    PrecioBase=@PrecioBase,Activo=@Activo WHERE IdServicio=@IdServicio;
GO
CREATE OR ALTER PROCEDURE sp_EliminarServicio @IdServicio INT AS
    DELETE FROM Servicio WHERE IdServicio=@IdServicio;
GO

-- ============================================================
-- SP - ORDEN
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarOrdenes AS
    SELECT o.*, c.Nombres+' '+c.Apellidos AS NombreCliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Orden o
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    ORDER BY o.FechaIngreso DESC;
GO
CREATE OR ALTER PROCEDURE sp_ListarOrdenesPorEstado @Estado VARCHAR(20) AS
    SELECT o.*, c.Nombres+' '+c.Apellidos AS NombreCliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Orden o
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE o.Estado=@Estado ORDER BY o.FechaIngreso DESC;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerOrdenPorId @IdOrden INT AS
    SELECT o.*, c.Nombres+' '+c.Apellidos AS NombreCliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Orden o
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE o.IdOrden=@IdOrden;
GO
CREATE OR ALTER PROCEDURE sp_InsertarOrden
    @IdCliente INT, @IdMecanico INT, @Observaciones VARCHAR(500),
    @IdOrden INT OUTPUT AS
    INSERT INTO Orden (IdCliente,IdMecanico,Observaciones)
    VALUES (@IdCliente,@IdMecanico,@Observaciones);
    SET @IdOrden=SCOPE_IDENTITY();
GO
CREATE OR ALTER PROCEDURE sp_CambiarEstadoOrden @IdOrden INT, @Estado VARCHAR(20) AS
    UPDATE Orden SET Estado=@Estado,
    FechaSalida=CASE WHEN @Estado='Pagado' THEN GETDATE() ELSE FechaSalida END
    WHERE IdOrden=@IdOrden;
GO

-- ============================================================
-- SP - DETALLE ORDEN
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarInyectoresPorOrden @IdOrden INT AS
    SELECT di.*, i.Modelo, i.Marca FROM DetalleInyector di
    INNER JOIN Inyector i ON di.IdInyector=i.IdInyector
    WHERE di.IdOrden=@IdOrden;
GO
CREATE OR ALTER PROCEDURE sp_ListarServiciosPorOrden @IdOrden INT AS
    SELECT ds.*, s.Nombre AS NombreServicio FROM DetalleServicio ds
    INNER JOIN Servicio s ON ds.IdServicio=s.IdServicio
    WHERE ds.IdOrden=@IdOrden;
GO
CREATE OR ALTER PROCEDURE sp_AgregarInyectorOrden
    @IdOrden INT, @IdInyector INT, @Cantidad INT AS
    INSERT INTO DetalleInyector (IdOrden,IdInyector,Cantidad)
    VALUES (@IdOrden,@IdInyector,@Cantidad);
GO
CREATE OR ALTER PROCEDURE sp_AgregarServicioOrden
    @IdOrden INT, @IdServicio INT, @Cantidad INT, @PrecioUnitario DECIMAL(10,2) AS
    INSERT INTO DetalleServicio (IdOrden,IdServicio,Cantidad,PrecioUnitario)
    VALUES (@IdOrden,@IdServicio,@Cantidad,@PrecioUnitario);
    UPDATE Orden SET Total=(
        SELECT ISNULL(SUM(Cantidad*PrecioUnitario),0)
        FROM DetalleServicio WHERE IdOrden=@IdOrden)
    WHERE IdOrden=@IdOrden;
GO
CREATE OR ALTER PROCEDURE sp_EliminarDetalleInyector @IdDetalle INT AS
    DELETE FROM DetalleInyector WHERE IdDetalle=@IdDetalle;
GO
CREATE OR ALTER PROCEDURE sp_EliminarDetalleServicio @IdDetalle INT AS
    DECLARE @idOrden INT;
    SELECT @idOrden=IdOrden FROM DetalleServicio WHERE IdDetalle=@IdDetalle;
    DELETE FROM DetalleServicio WHERE IdDetalle=@IdDetalle;
    UPDATE Orden SET Total=(
        SELECT ISNULL(SUM(Cantidad*PrecioUnitario),0)
        FROM DetalleServicio WHERE IdOrden=@idOrden)
    WHERE IdOrden=@idOrden;
GO

-- ============================================================
-- SP - RECIBO
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ListarRecibos AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    ORDER BY r.FechaPago DESC;
GO
CREATE OR ALTER PROCEDURE sp_ListarRecibosPorMes @Mes INT, @Anio INT AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE MONTH(r.FechaPago)=@Mes AND YEAR(r.FechaPago)=@Anio
    ORDER BY r.FechaPago DESC;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerReciboPorId @IdRecibo INT AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE r.IdRecibo=@IdRecibo;
GO
CREATE OR ALTER PROCEDURE sp_ObtenerReciboPorOrden @IdOrden INT AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE r.IdOrden=@IdOrden;
GO
CREATE OR ALTER PROCEDURE sp_InsertarRecibo
    @IdOrden INT, @Monto DECIMAL(10,2), @MetodoPago VARCHAR(20),
    @NumOperacion VARCHAR(100), @IdRecibo INT OUTPUT AS
    INSERT INTO Recibo (IdOrden,Monto,MetodoPago,NumOperacion)
    VALUES (@IdOrden,@Monto,@MetodoPago,@NumOperacion);
    SET @IdRecibo=SCOPE_IDENTITY();
GO

-- ============================================================
-- SP - REPORTE MENSUAL
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ReporteMensual @Mes INT, @Anio INT AS
    SELECT
        COUNT(DISTINCT o.IdOrden) AS TotalOrdenes,
        COUNT(DISTINCT CASE WHEN o.Estado='Pagado' THEN o.IdOrden END) AS OrdenesAtendidas,
        ISNULL(SUM(r.Monto),0) AS IngresoTotal
    FROM Orden o
    LEFT JOIN Recibo r ON o.IdOrden=r.IdOrden
        AND MONTH(r.FechaPago)=@Mes AND YEAR(r.FechaPago)=@Anio
    WHERE MONTH(o.FechaIngreso)=@Mes AND YEAR(o.FechaIngreso)=@Anio;
GO
CREATE OR ALTER PROCEDURE sp_ServiciosMasUsadosMes @Mes INT, @Anio INT AS
    SELECT TOP 5 s.Nombre, SUM(ds.Cantidad) AS Cantidad,
           SUM(ds.Cantidad*ds.PrecioUnitario) AS Total
    FROM DetalleServicio ds
    INNER JOIN Servicio s ON ds.IdServicio=s.IdServicio
    INNER JOIN Orden    o ON ds.IdOrden=o.IdOrden
    WHERE MONTH(o.FechaIngreso)=@Mes AND YEAR(o.FechaIngreso)=@Anio
    GROUP BY s.Nombre ORDER BY Cantidad DESC;
GO
CREATE OR ALTER PROCEDURE sp_InyectoresMasAtendidosMes @Mes INT, @Anio INT AS
    SELECT TOP 5 i.Modelo+' ('+ISNULL(i.Marca,'')+')' AS Nombre,
           SUM(di.Cantidad) AS Cantidad
    FROM DetalleInyector di
    INNER JOIN Inyector i ON di.IdInyector=i.IdInyector
    INNER JOIN Orden    o ON di.IdOrden=o.IdOrden
    WHERE MONTH(o.FechaIngreso)=@Mes AND YEAR(o.FechaIngreso)=@Anio
    GROUP BY i.Modelo, i.Marca ORDER BY Cantidad DESC;
GO

-- ============================================================
-- SP - REPORTE POR DIA
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ReportePorDia @Fecha DATE AS
    SELECT
        COUNT(DISTINCT o.IdOrden) AS TotalOrdenes,
        COUNT(DISTINCT CASE WHEN o.Estado='Pagado' THEN o.IdOrden END) AS OrdenesAtendidas,
        ISNULL(SUM(r.Monto),0) AS IngresoTotal
    FROM Orden o
    LEFT JOIN Recibo r ON o.IdOrden=r.IdOrden
        AND CAST(r.FechaPago AS DATE)=@Fecha
    WHERE CAST(o.FechaIngreso AS DATE)=@Fecha;
GO
CREATE OR ALTER PROCEDURE sp_ServiciosPorDia @Fecha DATE AS
    SELECT TOP 5 s.Nombre, SUM(ds.Cantidad) AS Cantidad,
           SUM(ds.Cantidad*ds.PrecioUnitario) AS Total
    FROM DetalleServicio ds
    INNER JOIN Servicio s ON ds.IdServicio=s.IdServicio
    INNER JOIN Orden    o ON ds.IdOrden=o.IdOrden
    WHERE CAST(o.FechaIngreso AS DATE)=@Fecha
    GROUP BY s.Nombre ORDER BY Cantidad DESC;
GO
CREATE OR ALTER PROCEDURE sp_InyectoresPorDia @Fecha DATE AS
    SELECT TOP 5 i.Modelo+' ('+ISNULL(i.Marca,'')+')' AS Nombre,
           SUM(di.Cantidad) AS Cantidad
    FROM DetalleInyector di
    INNER JOIN Inyector i ON di.IdInyector=i.IdInyector
    INNER JOIN Orden    o ON di.IdOrden=o.IdOrden
    WHERE CAST(o.FechaIngreso AS DATE)=@Fecha
    GROUP BY i.Modelo, i.Marca ORDER BY Cantidad DESC;
GO
CREATE OR ALTER PROCEDURE sp_RecibosPorDia @Fecha DATE AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE CAST(r.FechaPago AS DATE)=@Fecha
    ORDER BY r.FechaPago DESC;
GO

-- ============================================================
-- SP - REPORTE POR SEMANA
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ReportePorSemana @FechaInicio DATE, @FechaFin DATE AS
    SELECT
        COUNT(DISTINCT o.IdOrden) AS TotalOrdenes,
        COUNT(DISTINCT CASE WHEN o.Estado='Pagado' THEN o.IdOrden END) AS OrdenesAtendidas,
        ISNULL(SUM(r.Monto),0) AS IngresoTotal
    FROM Orden o
    LEFT JOIN Recibo r ON o.IdOrden=r.IdOrden
        AND CAST(r.FechaPago AS DATE) BETWEEN @FechaInicio AND @FechaFin
    WHERE CAST(o.FechaIngreso AS DATE) BETWEEN @FechaInicio AND @FechaFin;
GO
CREATE OR ALTER PROCEDURE sp_ServiciosPorSemana @FechaInicio DATE, @FechaFin DATE AS
    SELECT TOP 5 s.Nombre, SUM(ds.Cantidad) AS Cantidad,
           SUM(ds.Cantidad*ds.PrecioUnitario) AS Total
    FROM DetalleServicio ds
    INNER JOIN Servicio s ON ds.IdServicio=s.IdServicio
    INNER JOIN Orden    o ON ds.IdOrden=o.IdOrden
    WHERE CAST(o.FechaIngreso AS DATE) BETWEEN @FechaInicio AND @FechaFin
    GROUP BY s.Nombre ORDER BY Cantidad DESC;
GO
CREATE OR ALTER PROCEDURE sp_InyectoresPorSemana @FechaInicio DATE, @FechaFin DATE AS
    SELECT TOP 5 i.Modelo+' ('+ISNULL(i.Marca,'')+')' AS Nombre,
           SUM(di.Cantidad) AS Cantidad
    FROM DetalleInyector di
    INNER JOIN Inyector i ON di.IdInyector=i.IdInyector
    INNER JOIN Orden    o ON di.IdOrden=o.IdOrden
    WHERE CAST(o.FechaIngreso AS DATE) BETWEEN @FechaInicio AND @FechaFin
    GROUP BY i.Modelo, i.Marca ORDER BY Cantidad DESC;
GO
CREATE OR ALTER PROCEDURE sp_RecibosPorSemana @FechaInicio DATE, @FechaFin DATE AS
    SELECT r.*, c.Nombres+' '+c.Apellidos AS NombreCliente, c.DNI AS DNICliente,
           m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Recibo r
    INNER JOIN Orden    o ON r.IdOrden=o.IdOrden
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    WHERE CAST(r.FechaPago AS DATE) BETWEEN @FechaInicio AND @FechaFin
    ORDER BY r.FechaPago DESC;
GO

-- ============================================================
-- DATOS DE PRUEBA
-- ============================================================
INSERT INTO Rol VALUES ('Administrador');
INSERT INTO Rol VALUES ('Usuario');

-- admin / admin123
INSERT INTO Usuario VALUES ('Administrador','admin',
    '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',1,1);
-- user / user123
INSERT INTO Usuario VALUES ('Usuario','user',
    'e606e38b0d8c19b24cf0ee3808183162ea7cd63ff7912dbb22b5e803286b4446',2,1);

INSERT INTO Mecanico VALUES ('Giancarlo','','Inyectores Diesel','',1);

INSERT INTO Inyector VALUES ('0445110XXX','Bosch','Inyector common rail diesel',1);
INSERT INTO Inyector VALUES ('23670-0L090','Denso','Inyector Toyota Hilux',1);
INSERT INTO Inyector VALUES ('EJDR00001Z','Delphi','Inyector Ford Ranger',1);
INSERT INTO Inyector VALUES ('0445120XXX','Bosch','Inyector camión',1);

INSERT INTO Servicio VALUES ('Limpieza ultrasónica','Limpieza completa con ultrasonido',80.00,1);
INSERT INTO Servicio VALUES ('Prueba de caudal','Medición de caudal y apertura',50.00,1);
INSERT INTO Servicio VALUES ('Cambio de sellos','Reemplazo de sellos y o-rings',30.00,1);
INSERT INTO Servicio VALUES ('Limpieza + Prueba + Sellos','Servicio completo de inyectores',140.00,1);
INSERT INTO Servicio VALUES ('Diagnóstico','Solo diagnóstico sin reparación',20.00,1);
GO

-- ============================================================
-- SP - DASHBOARD (al final, después de datos de prueba)
-- ============================================================
CREATE PROCEDURE sp_Dashboard AS
    SELECT
        (SELECT COUNT(*) FROM Orden
            WHERE CAST(FechaIngreso AS DATE) = CAST(GETDATE() AS DATE)) AS OrdenesTotalHoy,
        (SELECT COUNT(*) FROM Orden WHERE Estado = 'Pendiente')          AS OrdenesPendientes,
        (SELECT COUNT(*) FROM Orden WHERE Estado = 'En Proceso')         AS OrdenesEnProceso,
        (SELECT COUNT(*) FROM Orden WHERE Estado = 'Terminado')          AS OrdenesTerminadas,
        (SELECT COUNT(*) FROM Orden WHERE Estado = 'Pagado'
            AND MONTH(FechaSalida) = MONTH(GETDATE())
            AND YEAR(FechaSalida)  = YEAR(GETDATE()))                    AS OrdenesPagadas,
        (SELECT ISNULL(SUM(Monto),0) FROM Recibo
            WHERE MONTH(FechaPago) = MONTH(GETDATE())
            AND   YEAR(FechaPago)  = YEAR(GETDATE()))                    AS IngresosMes,
        (SELECT COUNT(*) FROM Cliente)                                   AS TotalClientes;
GO
CREATE PROCEDURE sp_UltimasOrdenes @Top INT = 5 AS
    SELECT TOP (@Top)
        o.IdOrden, o.Estado, o.FechaIngreso, o.Total,
        c.Nombres+' '+c.Apellidos AS NombreCliente,
        m.Nombres+' '+m.Apellidos AS NombreMecanico
    FROM Orden o
    INNER JOIN Cliente  c ON o.IdCliente=c.IdCliente
    INNER JOIN Mecanico m ON o.IdMecanico=m.IdMecanico
    ORDER BY o.FechaIngreso DESC;
GO

PRINT '===========================================';
PRINT 'Base de datos TallerInyectores creada OK';
PRINT '===========================================';
PRINT 'Admin:    admin / admin123';
PRINT 'Usuario:  user  / user123';
PRINT 'Mecanico: Giancarlo';
PRINT '===========================================';
