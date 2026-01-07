
-- 1. Crear la base de datos (si no existe)
IF DB_ID('PianosStamburgo') IS NULL
BEGIN
    CREATE DATABASE PianosStamburgo;
END
GO

-- 2. Usar la base de datos
USE PianosStamburgo;
GO

-- 3. Crear tabla Barrio
IF OBJECT_ID('dbo.Barrio', 'U') IS NOT NULL
    DROP TABLE dbo.Barrio;
GO

CREATE TABLE dbo.Barrio (
    id_barrio INT IDENTITY(1,1) NOT NULL,
    barrio VARCHAR(50) NULL,
    CONSTRAINT PK_Barrio PRIMARY KEY CLUSTERED (id_barrio ASC)
);
GO

-- 4. Crear tabla Producto
IF OBJECT_ID('dbo.Producto', 'U') IS NOT NULL
    DROP TABLE dbo.Producto;
GO

CREATE TABLE dbo.Producto (
    id_producto INT IDENTITY(1,1) NOT NULL,
    titulo VARCHAR(50) NULL,
    descripcion VARCHAR(500) NULL,
    precio FLOAT NULL,  -- ⚠️ Se mantiene como FLOAT para compatibilidad, pero NO recomendado para precios
    CONSTRAINT PK_Producto PRIMARY KEY CLUSTERED (id_producto ASC)
);
GO

-- 5. Crear tabla Usuario
IF OBJECT_ID('dbo.Usuario', 'U') IS NOT NULL
    DROP TABLE dbo.Usuario;
GO

CREATE TABLE dbo.Usuario (
    id_usuario INT IDENTITY(1,1) NOT NULL,
    nombre VARCHAR(50) NULL,
    apellido VARCHAR(50) NULL,
    calle VARCHAR(50) NULL,
    numero INT NULL,
    id_barrio INT NULL,
    email VARCHAR(50) NULL,
    telefono VARCHAR(50) NULL,
    nombreUsuario VARCHAR(50) NULL,
    password VARCHAR(50) NULL,
    CONSTRAINT PK_Usuario PRIMARY KEY CLUSTERED (id_usuario ASC)
);
GO

-- 6. Crear tabla Pedido
IF OBJECT_ID('dbo.Pedido', 'U') IS NOT NULL
    DROP TABLE dbo.Pedido;
GO

CREATE TABLE dbo.Pedido (
    id_pedido INT IDENTITY(1,1) NOT NULL,
    id_usuario INT NULL,
    fecha DATETIME NULL,
    CONSTRAINT PK_Pedido PRIMARY KEY CLUSTERED (id_pedido ASC)
);
GO

-- 7. Crear tabla Detalle_pedido
IF OBJECT_ID('dbo.Detalle_pedido', 'U') IS NOT NULL
    DROP TABLE dbo.Detalle_pedido;
GO

CREATE TABLE dbo.Detalle_pedido (
    id_detalle INT IDENTITY(1,1) NOT NULL,
    id_pedido INT NULL,
    id_producto INT NULL,
    CONSTRAINT PK_Detalle_pedido PRIMARY KEY CLUSTERED (id_detalle ASC)
);
GO

-- 8. Agregar claves foráneas (relaciones)

-- FK: Usuario -> Barrio
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Usuario_Barrio')
    ALTER TABLE dbo.Usuario DROP CONSTRAINT FK_Usuario_Barrio;
GO

ALTER TABLE dbo.Usuario
ADD CONSTRAINT FK_Usuario_Barrio
FOREIGN KEY (id_barrio) REFERENCES dbo.Barrio(id_barrio);
GO

-- FK: Pedido -> Usuario
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Pedido_Usuario')
    ALTER TABLE dbo.Pedido DROP CONSTRAINT FK_Pedido_Usuario;
GO

ALTER TABLE dbo.Pedido
ADD CONSTRAINT FK_Pedido_Usuario
FOREIGN KEY (id_usuario) REFERENCES dbo.Usuario(id_usuario);
GO

-- FK: Detalle_pedido -> Pedido
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Detalle_pedido_Pedido')
    ALTER TABLE dbo.Detalle_pedido DROP CONSTRAINT FK_Detalle_pedido_Pedido;
GO

ALTER TABLE dbo.Detalle_pedido
ADD CONSTRAINT FK_Detalle_pedido_Pedido
FOREIGN KEY (id_pedido) REFERENCES dbo.Pedido(id_pedido);
GO

-- FK: Detalle_pedido -> Producto
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Detalle_pedido_Producto')
    ALTER TABLE dbo.Detalle_pedido DROP CONSTRAINT FK_Detalle_pedido_Producto;
GO

ALTER TABLE dbo.Detalle_pedido
ADD CONSTRAINT FK_Detalle_pedido_Producto
FOREIGN KEY (id_producto) REFERENCES dbo.Producto(id_producto);
GO

-- ✅ ¡Base de datos creada con éxito!
PRINT 'Base de datos "pianosStamburgo" creada correctamente con todas las tablas y relaciones.';
