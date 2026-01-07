USE pianosStamburgo;
GO
--Productos
INSERT INTO Producto (titulo, descripcion, precio) VALUES
('Steinway & Sons Model B', 
 'Considerada la marca más prestigiosa del mundo. Usada en conservatorios y salas de concierto.',
 120000),
('Yamaha U1', 
 'Líder mundial en pianos. Excelente calidad-precio, durabilidad y consistencia.',
 40000),
('Kawai K-300', 
 'Innovación tecnológica y teclados de madera. Sonido cálido y equilibrado.',
 35000),
('Bösendorfer 225', 
 'Marca de lujo con 190+ años. Sonido rico, resonante y rango extendido.',
 160000),
('Fazioli F278', 
 'Fabricación artesanal italiana de ultra lujo. Usado por pianistas de élite.',
 200000);

-------------------------------------------------------------------------------------------
-------------------------------------------------------------------------------------------

USE [PianosStamburgo]
GO
SET IDENTITY_INSERT [dbo].[Barrio] ON 
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (1, N'25 de Mayo')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (2, N'9 de Julio')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (3, N'Centro')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (4, N'1ero de Mayo')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (5, N'3 de Febrero')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (6, N'Malvinas')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (7, N'Sargento Cabral')
GO
INSERT [dbo].[Barrio] ([id_barrio], [barrio]) VALUES (8, N'San Pedrito')
GO
SET IDENTITY_INSERT [dbo].[Barrio] OFF
GO
SET IDENTITY_INSERT [dbo].[Usuario] ON 
GO
INSERT [dbo].[Usuario] ([id_usuario], [nombre], [apellido], [calle], [numero], [id_barrio], [email], [telefono], [nombreUsuario], [password]) VALUES (1, N'Juan', N'viñuela', N'Belgrano s/n', 0, 3, N'juanmvortiz@gmail.com', N'123456', N'admin', N'admin')
GO
INSERT [dbo].[Usuario] ([id_usuario], [nombre], [apellido], [calle], [numero], [id_barrio], [email], [telefono], [nombreUsuario], [password]) VALUES (2, N'Jose', N'Ortiz', N'sarmiento 11', 45, 1, N'josemanuel@hotmail.com', N'3885162589', N'jm', N'1234')
GO
INSERT [dbo].[Usuario] ([id_usuario], [nombre], [apellido], [calle], [numero], [id_barrio], [email], [telefono], [nombreUsuario], [password]) VALUES (5, N'ile', N'iba', N'sarmiento ', 45, 6, N'ileiba@hotmail.com', N'3885698521', N'II', N'1234')
GO
SET IDENTITY_INSERT [dbo].[Usuario] OFF
GO















