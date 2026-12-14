-- =========================================================================================
-- Script de Base de Datos: SII_Tutorias_MVC
-- Motor: Microsoft SQL Server / LocalDB
-- Descripción: Creación de tablas y carga de datos de prueba para el módulo de Tutorías.
-- =========================================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'SII_Tutorias_MVC')
BEGIN
    CREATE DATABASE [SII_Tutorias_MVC];
END
GO

USE [SII_Tutorias_MVC];
GO

-- 1. Creación de Tablas (si no existen)
IF OBJECT_ID(N'dbo.Docentes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Docentes] (
        [DocenteId]           NVARCHAR(20)  NOT NULL,
        [Nombre]              NVARCHAR(100) NOT NULL,
        [Apellido]            NVARCHAR(100) NOT NULL,
        [CorreoInstitucional] NVARCHAR(150) NOT NULL,
        [MaxTutorados]        INT           NOT NULL,
        [Activo]              BIT           NOT NULL,
        CONSTRAINT [PK_Docentes] PRIMARY KEY ([DocenteId])
    );
END
GO

IF OBJECT_ID(N'dbo.Estudiantes', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Estudiantes] (
        [EstudianteId]                  NVARCHAR(20)  NOT NULL,
        [Nombre]                        NVARCHAR(100) NOT NULL,
        [Apellido]                      NVARCHAR(100) NOT NULL,
        [CarreraClave]                  NVARCHAR(10)  NOT NULL,
        [Semestre]                      INT           NOT NULL,
        [Grupo]                         NVARCHAR(10)  NOT NULL,
        [Genero]                        NVARCHAR(15)  NOT NULL CONSTRAINT [DF_Estudiantes_Genero] DEFAULT N'Hombre',
        [EstudioSocioeconomicoCompleto] BIT           NOT NULL,
        [Vulnerabilidad]                BIT           NOT NULL,
        CONSTRAINT [PK_Estudiantes] PRIMARY KEY ([EstudianteId]),
        CONSTRAINT [CK_Estudiantes_Genero] CHECK ([Genero] IN (N'Hombre', N'Mujer'))
    );

    CREATE INDEX [IX_Estudiantes_CarreraClave_Semestre_Grupo]
        ON [dbo].[Estudiantes] ([CarreraClave], [Semestre], [Grupo]);
END
ELSE IF COL_LENGTH(N'dbo.Estudiantes', N'Genero') IS NULL
BEGIN
    ALTER TABLE [dbo].[Estudiantes]
        ADD [Genero] NVARCHAR(15) NOT NULL CONSTRAINT [DF_Estudiantes_Genero] DEFAULT N'Hombre';

    ALTER TABLE [dbo].[Estudiantes]
        ADD CONSTRAINT [CK_Estudiantes_Genero] CHECK ([Genero] IN (N'Hombre', N'Mujer'));
END
GO

IF OBJECT_ID(N'dbo.AsignacionesTutoria', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[AsignacionesTutoria] (
        [AsignacionId]    INT           IDENTITY(1,1) NOT NULL,
        [EstudianteId]    NVARCHAR(20)  NOT NULL,
        [DocenteId]       NVARCHAR(20)  NOT NULL,
        [PeriodoLectivo]  NVARCHAR(10)  NOT NULL,
        [FechaAsignacion] DATETIME2     NOT NULL,
        [Estatus]         NVARCHAR(450) NOT NULL,
        CONSTRAINT [PK_AsignacionesTutoria] PRIMARY KEY ([AsignacionId]),
        CONSTRAINT [FK_AsignacionesTutoria_Docentes_DocenteId]
            FOREIGN KEY ([DocenteId]) REFERENCES [dbo].[Docentes] ([DocenteId]) ON DELETE CASCADE,
        CONSTRAINT [FK_AsignacionesTutoria_Estudiantes_EstudianteId]
            FOREIGN KEY ([EstudianteId]) REFERENCES [dbo].[Estudiantes] ([EstudianteId]) ON DELETE CASCADE
    );

    CREATE INDEX [IX_AsignacionesTutoria_DocenteId]
        ON [dbo].[AsignacionesTutoria] ([DocenteId]);

    CREATE INDEX [IX_AsignacionesTutoria_EstudianteId_Estatus]
        ON [dbo].[AsignacionesTutoria] ([EstudianteId], [Estatus]);
END
GO

-- 2. Limpieza e Inserción de Datos de Prueba
DELETE FROM [dbo].[AsignacionesTutoria];
DELETE FROM [dbo].[Estudiantes];
DELETE FROM [dbo].[Docentes];
GO

-- 2.1 Insertar Docentes
INSERT INTO [dbo].[Docentes] ([DocenteId], [Nombre], [Apellido], [CorreoInstitucional], [MaxTutorados], [Activo])
VALUES
(N'DOC-001', N'Carlos Humberto', N'Sánchez Gómez',  N'carlos.sanchez@instituto.edu.mx', 40, 1),
(N'DOC-002', N'Mirna Guadalupe', N'Pérez Chu',      N'mirna.perez@instituto.edu.mx',    40, 1),
(N'DOC-003', N'Rosa Angélica',   N'Martínez Ortiz', N'rosa.martinez@instituto.edu.mx',  40, 1),
(N'DOC-004', N'Javier Fernando', N'López Morales',  N'javier.lopez@instituto.edu.mx',   40, 1),
(N'DOC-005', N'Patricia Elena',  N'Balam Cocom',    N'patricia.balam@instituto.edu.mx', 40, 1),
(N'DOC-006', N'Roberto Carlos',  N'Poot Cauich',    N'roberto.poot@instituto.edu.mx',   40, 1),
(N'DOC-007', N'Laura Victoria',  N'Tzab Ek',        N'laura.tzab@instituto.edu.mx',     40, 0);
GO

-- 2.2 Insertar Estudiantes Pendientes de Asignar (26 estudiantes sin tutor)
INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
VALUES
-- 1.er Semestre (Prioritarios / Nuevo Ingreso)
(N'EST-2024-001', N'Alejandro',      N'Álvarez Pech',  N'ISC',  1, N'A', N'Hombre', 0, 1),
(N'EST-2024-002', N'Beatriz',        N'Canul Dzib',    N'ISC',  1, N'A', N'Mujer',  1, 0),
(N'EST-2024-003', N'César Daniel',   N'Flores Chan',   N'ISC',  1, N'A', N'Hombre', 0, 0),
(N'EST-2024-006', N'Mariana',        N'Cámara Uicab',  N'ISC',  1, N'A', N'Mujer',  1, 0),
(N'EST-2024-007', N'Luis Ángel',     N'Díaz Novelo',   N'ISC',  1, N'A', N'Hombre', 0, 1),
(N'EST-2024-004', N'Diana Laura',    N'González Moo',  N'ISC',  1, N'B', N'Mujer',  1, 1),
(N'EST-2024-008', N'Sofía Fernanda', N'Euan Tun',      N'ISC',  1, N'B', N'Mujer',  1, 0),
(N'EST-2024-009', N'Ricardo',        N'Gómez Chablé',  N'ISC',  1, N'B', N'Hombre', 0, 0),
(N'EST-2024-005', N'Esteban',        N'Herrera Uc',    N'TICS', 1, N'A', N'Hombre', 0, 1),
(N'EST-2024-010', N'Valeria',        N'Huchim May',    N'TICS', 1, N'A', N'Mujer',  1, 0),
(N'EST-2024-011', N'Diego Armando',  N'Kantún Balam',  N'TICS', 1, N'A', N'Hombre', 0, 1),
(N'EST-2024-012', N'Andrea',         N'Lugo Chi',      N'ANIM', 1, N'A', N'Mujer',  1, 0),
(N'EST-2024-013', N'Emiliano',       N'Manzanero Yam', N'ANIM', 1, N'A', N'Hombre', 0, 0),
(N'EST-2024-014', N'Paola',          N'Navarrete Mex', N'IND',  1, N'A', N'Mujer',  1, 1),
(N'EST-2024-015', N'Sebastián',      N'Osorio Poot',   N'IND',  1, N'A', N'Hombre', 1, 0),
-- Semestres Superiores (3.°, 5.°, 7.°)
(N'EST-2023-101', N'Fabiola',        N'Itzá Cahuich',  N'ISC',  3, N'A', N'Mujer',  1, 0),
(N'EST-2023-102', N'Gabriel',        N'Juárez Ku',     N'ISC',  3, N'A', N'Hombre', 1, 1),
(N'EST-2023-103', N'Ximena',         N'Paredes Tuz',   N'ISC',  3, N'B', N'Mujer',  0, 0),
(N'EST-2023-104', N'Mauricio',       N'Quintal Hau',   N'TICS', 3, N'A', N'Hombre', 1, 0),
(N'EST-2023-105', N'Daniela',        N'Rosado Ek',     N'IND',  3, N'A', N'Mujer',  0, 1),
(N'EST-2022-201', N'Héctor',         N'Lara May',      N'TICS', 5, N'A', N'Hombre', 0, 0),
(N'EST-2022-202', N'Iris',           N'Méndez Pool',   N'ANIM', 5, N'A', N'Mujer',  1, 0),
(N'EST-2022-203', N'Óscar Iván',     N'Salazar Xool',  N'ANIM', 5, N'A', N'Hombre', 1, 1),
(N'EST-2022-204', N'Karina',         N'Tamayo Couoh',  N'ISC',  5, N'B', N'Mujer',  1, 0),
(N'EST-2021-301', N'Jorge',          N'Noh Chi',       N'ISC',  7, N'B', N'Hombre', 1, 0),
(N'EST-2021-302', N'Natalia',        N'Ucan Hoil',     N'IND',  7, N'A', N'Mujer',  0, 0);
GO

-- 2.3 Insertar Estudiantes Asignados a DOC-002 (Mirna Guadalupe - 12 tutorados)
INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
VALUES
(N'EST-MGP-001', N'Arturo',   N'Vargas Cetina', N'ISC',  2, N'B', N'Hombre', 1, 0),
(N'EST-MGP-002', N'Brenda',   N'Ceballos Miss', N'ISC',  2, N'B', N'Mujer',  0, 1),
(N'EST-MGP-003', N'Cristian', N'Pacheco Tzuc',  N'ISC',  2, N'B', N'Hombre', 1, 0),
(N'EST-MGP-004', N'Dafne',    N'Moguel Chan',   N'TICS', 2, N'A', N'Mujer',  1, 1),
(N'EST-MGP-005', N'Eduardo',  N'Zaldívar Puc',  N'TICS', 2, N'A', N'Hombre', 0, 0),
(N'EST-MGP-006', N'Fernanda', N'Cervera May',   N'TICS', 2, N'A', N'Mujer',  1, 0),
(N'EST-MGP-007', N'Gustavo',  N'Briceño Ku',    N'ISC',  4, N'A', N'Hombre', 1, 0),
(N'EST-MGP-008', N'Helena',   N'Solís Pech',    N'ISC',  4, N'A', N'Mujer',  0, 1),
(N'EST-MGP-009', N'Iván',     N'Ruz Cahuich',   N'ISC',  4, N'A', N'Hombre', 1, 0),
(N'EST-MGP-010', N'Jazmín',   N'Castillo Dzib', N'ANIM', 4, N'A', N'Mujer',  1, 0),
(N'EST-MGP-011', N'Kevin',    N'Borges Pool',   N'ANIM', 4, N'A', N'Hombre', 1, 1),
(N'EST-MGP-012', N'Liliana',  N'Arjona Chi',    N'IND',  4, N'A', N'Mujer',  0, 0);

INSERT INTO [dbo].[AsignacionesTutoria] ([EstudianteId], [DocenteId], [PeriodoLectivo], [FechaAsignacion], [Estatus])
SELECT [EstudianteId], N'DOC-002', N'2024-2', DATEADD(DAY, -25, SYSUTCDATETIME()), N'Activo'
FROM [dbo].[Estudiantes]
WHERE [EstudianteId] LIKE N'EST-MGP-%';
GO

-- 2.4 Insertar Estudiantes Asignados a DOC-003 (Rosa Angélica - 5 tutorados de 1.er semestre)
INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
VALUES
(N'EST-RAM-001', N'Marco Antonio', N'Pinzón Chulim', N'ANIM', 1, N'A', N'Hombre', 1, 0),
(N'EST-RAM-002', N'Nadia',         N'Gamboa Be',     N'ANIM', 1, N'A', N'Mujer',  0, 1),
(N'EST-RAM-003', N'Omar',          N'Peraza Tun',    N'IND',  1, N'A', N'Hombre', 1, 0),
(N'EST-RAM-004', N'Paulina',       N'Alcocer Mex',   N'IND',  1, N'A', N'Mujer',  1, 0),
(N'EST-RAM-005', N'Ramiro',        N'Escalante Noh', N'ISC',  1, N'B', N'Hombre', 0, 0);

INSERT INTO [dbo].[AsignacionesTutoria] ([EstudianteId], [DocenteId], [PeriodoLectivo], [FechaAsignacion], [Estatus])
SELECT [EstudianteId], N'DOC-003', N'2024-2', DATEADD(DAY, -10, SYSUTCDATETIME()), N'Activo'
FROM [dbo].[Estudiantes]
WHERE [EstudianteId] LIKE N'EST-RAM-%';
GO

-- 2.5 Generar Lotes para DOC-001 (38 tutorados), DOC-005 (40 tutorados - LLENO) y DOC-006 (22 tutorados)
DECLARE @Nombres TABLE (Idx INT, Valor NVARCHAR(50), Genero NVARCHAR(15));
INSERT INTO @Nombres VALUES
(0,N'Juan',N'Hombre'),(1,N'María',N'Mujer'),(2,N'Pedro',N'Hombre'),(3,N'Ana',N'Mujer'),(4,N'Luis',N'Hombre'),
(5,N'Carmen',N'Mujer'),(6,N'José',N'Hombre'),(7,N'Lucía',N'Mujer'),(8,N'Miguel',N'Hombre'),(9,N'Elena',N'Mujer');

DECLARE @Apellidos TABLE (Idx INT, Valor NVARCHAR(50));
INSERT INTO @Apellidos VALUES (0,N'García'),(1,N'Hernández'),(2,N'Martínez'),(3,N'López'),(4,N'González'),(5,N'Pérez'),(6,N'Rodríguez'),(7,N'Sánchez'),(8,N'Ramírez'),(9,N'Cruz');

DECLARE @i INT;
DECLARE @Mat NVARCHAR(20), @Nom NVARCHAR(100), @Ape NVARCHAR(100), @Gen NVARCHAR(15);

-- Lote DOC-001 (38 alumnos)
SET @i = 1;
WHILE @i <= 38
BEGIN
    SET @Mat = N'EST-HIST-' + RIGHT(N'000' + CAST(@i AS NVARCHAR(10)), 3);
    SELECT @Nom = Valor, @Gen = Genero FROM @Nombres WHERE Idx = (@i - 1) % 10;
    SELECT @Ape = a1.Valor + N' ' + a2.Valor
    FROM @Apellidos a1 CROSS JOIN @Apellidos a2
    WHERE a1.Idx = (@i - 1) % 10 AND a2.Idx = (@i * 3) % 10;

    INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
    VALUES (@Mat, @Nom, @Ape, N'ISC', 2, N'A', @Gen, CASE WHEN @i % 5 <> 0 THEN 1 ELSE 0 END, CASE WHEN @i % 7 = 0 THEN 1 ELSE 0 END);

    INSERT INTO [dbo].[AsignacionesTutoria] ([EstudianteId], [DocenteId], [PeriodoLectivo], [FechaAsignacion], [Estatus])
    VALUES (@Mat, N'DOC-001', N'2024-2', DATEADD(MONTH, -2, SYSUTCDATETIME()), N'Activo');

    SET @i = @i + 1;
END

-- Lote DOC-005 (40 alumnos - Tope máximo alcanzado)
SET @i = 1;
WHILE @i <= 40
BEGIN
    SET @Mat = N'EST-FULL-' + RIGHT(N'000' + CAST(@i AS NVARCHAR(10)), 3);
    SELECT @Nom = Valor, @Gen = Genero FROM @Nombres WHERE Idx = (@i - 1) % 10;
    SELECT @Ape = a1.Valor + N' ' + a2.Valor
    FROM @Apellidos a1 CROSS JOIN @Apellidos a2
    WHERE a1.Idx = (@i - 1) % 10 AND a2.Idx = (@i * 3) % 10;

    INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
    VALUES (@Mat, @Nom, @Ape, N'IND', 6, N'A', @Gen, CASE WHEN @i % 5 <> 0 THEN 1 ELSE 0 END, CASE WHEN @i % 7 = 0 THEN 1 ELSE 0 END);

    INSERT INTO [dbo].[AsignacionesTutoria] ([EstudianteId], [DocenteId], [PeriodoLectivo], [FechaAsignacion], [Estatus])
    VALUES (@Mat, N'DOC-005', N'2024-2', DATEADD(MONTH, -1, SYSUTCDATETIME()), N'Activo');

    SET @i = @i + 1;
END

-- Lote DOC-006 (22 alumnos)
SET @i = 1;
WHILE @i <= 22
BEGIN
    SET @Mat = N'EST-RCP-' + RIGHT(N'000' + CAST(@i AS NVARCHAR(10)), 3);
    SELECT @Nom = Valor, @Gen = Genero FROM @Nombres WHERE Idx = (@i - 1) % 10;
    SELECT @Ape = a1.Valor + N' ' + a2.Valor
    FROM @Apellidos a1 CROSS JOIN @Apellidos a2
    WHERE a1.Idx = (@i - 1) % 10 AND a2.Idx = (@i * 3) % 10;

    INSERT INTO [dbo].[Estudiantes] ([EstudianteId], [Nombre], [Apellido], [CarreraClave], [Semestre], [Grupo], [Genero], [EstudioSocioeconomicoCompleto], [Vulnerabilidad])
    VALUES (@Mat, @Nom, @Ape, N'TICS', 4, N'B', @Gen, CASE WHEN @i % 5 <> 0 THEN 1 ELSE 0 END, CASE WHEN @i % 7 = 0 THEN 1 ELSE 0 END);

    INSERT INTO [dbo].[AsignacionesTutoria] ([EstudianteId], [DocenteId], [PeriodoLectivo], [FechaAsignacion], [Estatus])
    VALUES (@Mat, N'DOC-006', N'2024-2', DATEADD(MONTH, -1, SYSUTCDATETIME()), N'Activo');

    SET @i = @i + 1;
END
GO
