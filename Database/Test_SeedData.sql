-- Datos de prueba para la base "Test" (mismos que siembra DbSeeder.cs al
-- iniciar la app si las tablas están vacías). Ejecutar después de
-- Test_CreateSchema.sql.

SET IDENTITY_INSERT [Asesores] ON;

INSERT INTO [Asesores] ([Id], [CodigoUnico], [Nombre], [Nivel], [JefeInmediatoId]) VALUES
(1, 'J001', 'Marta Reyes',  1, NULL),
(2, 'J002', 'Carlos Pineda', 1, NULL),
(3, 'A001', 'Luis Gómez',   2, 1),
(4, 'A002', 'Ana Morales',  2, 1),
(5, 'A003', 'Jorge Pérez',  2, 2);

SET IDENTITY_INSERT [Asesores] OFF;
GO

SET IDENTITY_INSERT [Clientes] ON;

INSERT INTO [Clientes] ([Id], [CodigoUnico], [Nombre], [Direccion], [Telefono], [Email], [AsesorId]) VALUES
(1, 'C001', 'Ferretería El Sol',       '5a Av. 10-20, Zona 1',   '22334455', 'contacto@elsol.com',       3),
(2, 'C002', 'Distribuidora Maya',      '12 Calle 4-56, Zona 4',  '22556677', 'ventas@distmaya.com',      3),
(3, 'C003', 'Comercial Las Américas',  'Blvd. Las Américas 3-21','23456789','info@lasamericas.com',     4),
(4, 'C004', 'Super Repuestos GT',      'Ruta 6, 8-10, Zona 9',   '24567890', 'compras@superrepuestos.com', 5);

SET IDENTITY_INSERT [Clientes] OFF;
GO

-- Nivel 1 (Jefe de Grupo): Marta Reyes (J001) y Carlos Pineda (J002) — sin JefeInmediatoId.
-- Nivel 2 (Asesor normal): Luis Gómez y Ana Morales reportan a Marta Reyes (jefe 1);
--                          Jorge Pérez reporta a Carlos Pineda (jefe 2).
-- Al consultar por Marta Reyes (jefe) deben verse los clientes de Luis Gómez y Ana Morales (C001-C003).
-- Al consultar por Ana Morales (asesor normal) debe verse solo su propio cliente (C003).
