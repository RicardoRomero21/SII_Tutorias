-- =========================================================================================
-- Migración Incremental: Agregar columna Genero a dbo.Estudiantes (Sin pérdida de datos)
-- Base de Datos: SII_Tutorias_MVC (SQL Server / LocalDB)
-- =========================================================================================

USE [SII_Tutorias_MVC];
GO

IF COL_LENGTH(N'dbo.Estudiantes', N'Genero') IS NULL
BEGIN
    ALTER TABLE [dbo].[Estudiantes]
        ADD [Genero] NVARCHAR(15) NOT NULL
            CONSTRAINT [DF_Estudiantes_Genero] DEFAULT N'Hombre';
END
GO

IF OBJECT_ID(N'dbo.CK_Estudiantes_Genero', N'C') IS NULL
BEGIN
    ALTER TABLE [dbo].[Estudiantes]
        ADD CONSTRAINT [CK_Estudiantes_Genero] CHECK ([Genero] IN (N'Hombre', N'Mujer'));
END
GO

-- Asignar género exacto a los estudiantes existentes según su nombre
UPDATE [dbo].[Estudiantes]
SET [Genero] = CASE
    WHEN [Nombre] IN (
        N'Beatriz', N'Mariana', N'Diana Laura', N'Sofía Fernanda', N'Valeria',
        N'Andrea', N'Paola', N'Fabiola', N'Ximena', N'Daniela', N'Iris',
        N'Karina', N'Natalia', N'Brenda', N'Dafne', N'Fernanda', N'Helena',
        N'Jazmín', N'Liliana', N'Nadia', N'Paulina', N'María', N'Ana',
        N'Carmen', N'Lucía', N'Elena'
    ) THEN N'Mujer'
    ELSE N'Hombre'
END;
GO
