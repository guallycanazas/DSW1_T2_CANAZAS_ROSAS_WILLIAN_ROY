/* Base de datos, tabla y procedimientos almacenados para vehículos. */

IF DB_ID(N'BDVEHICULOS2026') IS NULL
BEGIN
    CREATE DATABASE [BDVEHICULOS2026];
END;
GO

USE [BDVEHICULOS2026];
GO

IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculos
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Placa VARCHAR(10) NOT NULL,
        Marca VARCHAR(60) NOT NULL,
        Modelo VARCHAR(60) NOT NULL,
        Anio INT NOT NULL,
        Precio DECIMAL(10,2) NOT NULL,
        Estado VARCHAR(20) NOT NULL
    );
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ListarVehiculosPaginado
    @Pagina INT,
    @TamanoPagina INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Pagina < 1 SET @Pagina = 1;
    IF @TamanoPagina < 1 SET @TamanoPagina = 8;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    ORDER BY Id DESC
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS
    FETCH NEXT @TamanoPagina ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ObtenerVehiculoPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE Id = @Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_BuscarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE (@Marca = '' OR Marca LIKE '%' + @Marca + '%')
      AND (@Modelo = '' OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_BuscarVehiculosPaginado
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Pagina INT,
    @TamanoPagina INT
AS
BEGIN
    SET NOCOUNT ON;
    IF @Pagina < 1 SET @Pagina = 1;
    IF @TamanoPagina < 1 SET @TamanoPagina = 8;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM dbo.Vehiculos
    WHERE (@Marca = '' OR Marca LIKE '%' + @Marca + '%')
      AND (@Modelo = '' OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Id DESC
    OFFSET (@Pagina - 1) * @TamanoPagina ROWS
    FETCH NEXT @TamanoPagina ROWS ONLY;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ContarVehiculos
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT COUNT(1)
    FROM dbo.Vehiculos
    WHERE (@Marca = '' OR Marca LIKE '%' + @Marca + '%')
      AND (@Modelo = '' OR Modelo LIKE '%' + @Modelo + '%');
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);

    SELECT CONVERT(INT, SCOPE_IDENTITY()) AS Id;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Vehiculos
    WHERE Id = @Id;

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

/* El UPDATE condicionado evita reservar un vehículo si dejó de estar disponible. */
CREATE OR ALTER PROCEDURE dbo.usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
      AND Estado = 'Disponible';

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE dbo.usp_FinalizarReserva
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
      AND Estado = 'Reservado';

    SELECT @@ROWCOUNT AS FilasAfectadas;
END;
GO
