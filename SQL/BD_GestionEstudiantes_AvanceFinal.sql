/*
  BASE DE DATOS: BD_GestionEstudiantes_AvanceFinal
  Proyecto: AvanceFinal_SistemaGestionEstudiante

  CREA UNA BASE DE DATOS NUEVA E INDEPENDIENTE.
  No cambia de nombre ni modifica BD_GestionEstudiantes_Avance1.
  Ejecutar en SQL Server Management Studio (SSMS).

  Se crean las tablas:
      dbo.Estudiantes
      dbo.Materias
      dbo.Calificaciones

  Las 37 materias se incluyen como catálogo inicial.
  NO se insertan estudiantes ni calificaciones de ejemplo.
  Las notas se registran manualmente desde Windows Forms.
  NO existe módulo ni tabla de Profesores.

  Puede ejecutarse de nuevo sin duplicar materias.
*/
USE [master];
GO

IF DB_ID(N'BD_GestionEstudiantes_AvanceFinal') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [BD_GestionEstudiantes_AvanceFinal]');
END;
GO

USE [BD_GestionEstudiantes_AvanceFinal];
GO

-- 1. ESTUDIANTES
IF OBJECT_ID(N'dbo.Estudiantes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Estudiantes
    (
        IdEstudiante INT IDENTITY(1,1) NOT NULL,
        Cedula VARCHAR(20) NOT NULL,
        NombreCompleto NVARCHAR(100) NOT NULL,
        Edad INT NOT NULL,
        Correo VARCHAR(100) NOT NULL,
        Carrera NVARCHAR(100) NOT NULL,
        Bloque INT NOT NULL,
        CONSTRAINT PK_Estudiantes PRIMARY KEY (IdEstudiante),
        CONSTRAINT UQ_Estudiantes_Cedula UNIQUE (Cedula),
        CONSTRAINT CK_Estudiantes_Edad CHECK (Edad BETWEEN 1 AND 120),
        CONSTRAINT CK_Estudiantes_Bloque CHECK (Bloque BETWEEN 1 AND 9)
    );
END;
GO

-- 2. MATERIAS
IF OBJECT_ID(N'dbo.Materias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Materias
    (
        IdMateria INT IDENTITY(1,1) NOT NULL,
        CodigoMateria VARCHAR(15) NOT NULL,
        NombreMateria NVARCHAR(150) NOT NULL,
        Carrera NVARCHAR(100) NOT NULL,
        Bloque INT NOT NULL,
        CONSTRAINT PK_Materias PRIMARY KEY (IdMateria),
        CONSTRAINT UQ_Materias_Codigo UNIQUE (CodigoMateria),
        CONSTRAINT CK_Materias_Bloque CHECK (Bloque BETWEEN 1 AND 9)
    );
END;
GO

-- 3. CALIFICACIONES: la nota la ingresa el usuario del formulario.
IF OBJECT_ID(N'dbo.Calificaciones', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Calificaciones
    (
        IdCalificacion INT IDENTITY(1,1) NOT NULL,
        IdEstudiante INT NOT NULL,
        IdMateria INT NOT NULL,
        Nota DECIMAL(5,2) NOT NULL,
        CONSTRAINT PK_Calificaciones PRIMARY KEY (IdCalificacion),
        CONSTRAINT UQ_Calificaciones_EstudianteMateria UNIQUE (IdEstudiante, IdMateria),
        CONSTRAINT CK_Calificaciones_Nota CHECK (Nota BETWEEN 0 AND 100),
        CONSTRAINT FK_Calificaciones_Estudiantes FOREIGN KEY (IdEstudiante)
            REFERENCES dbo.Estudiantes (IdEstudiante),
        CONSTRAINT FK_Calificaciones_Materias FOREIGN KEY (IdMateria)
            REFERENCES dbo.Materias (IdMateria)
    );
END;
GO

-- 4. CATÁLOGO INICIAL DE MATERIAS (37 MATERIAS).
--    No se agregan notas predeterminadas ni estudiantes ficticios.
INSERT INTO dbo.Materias (CodigoMateria, NombreMateria, Carrera, Bloque)
SELECT v.CodigoMateria, v.NombreMateria, v.Carrera, v.Bloque
FROM (VALUES
    ('ISA-01', N'INTRODUCCIÓN A LA INFORMÁTICA', N'Ingeniería en Sistemas', 1),
    ('ISA-02', N'LÓGICA Y ALGORITMOS', N'Ingeniería en Sistemas', 1),
    ('ISA-03', N'INTRODUCCIÓN A LA INGENIERÍA DE SISTEMAS', N'Ingeniería en Sistemas', 1),
    ('ISA-04', N'MATEMÁTICA I', N'Ingeniería en Sistemas', 1),
    ('ISA-05', N'INGLÉS I', N'Ingeniería en Sistemas', 1),
    ('ISA-06', N'MATEMÁTICA II', N'Ingeniería en Sistemas', 2),
    ('ISA-07', N'INGLÉS II', N'Ingeniería en Sistemas', 2),
    ('ISA-08', N'ADMINISTRACIÓN Y ECONOMÍA BÁSICAS', N'Ingeniería en Sistemas', 2),
    ('ISA-09', N'PROGRAMACIÓN I', N'Ingeniería en Sistemas', 2),
    ('ISA-10', N'ESTADÍSTICA I', N'Ingeniería en Sistemas', 2),
    ('ISA-11', N'MATEMÁTICAS DISCRETAS', N'Ingeniería en Sistemas', 3),
    ('ISA-12', N'PROGRAMACIÓN II', N'Ingeniería en Sistemas', 3),
    ('ISA-13', N'ORGANIZACIÓN DE ARCHIVOS Y ESTRUCTURA DE DATOS', N'Ingeniería en Sistemas', 3),
    ('ISA-14', N'INGLÉS III', N'Ingeniería en Sistemas', 3),
    ('ISA-15', N'ESTADÍSTICA II', N'Ingeniería en Sistemas', 3),
    ('ISA-16', N'PROGRAMACIÓN III', N'Ingeniería en Sistemas', 4),
    ('ISA-17', N'BASE DE DATOS', N'Ingeniería en Sistemas', 4),
    ('ISA-18', N'ORGANIZACIÓN DE COMPUTADORAS', N'Ingeniería en Sistemas', 4),
    ('ISA-19', N'CONTABILIDAD BÁSICA', N'Ingeniería en Sistemas', 4),
    ('ISA-20', N'INGLÉS IV', N'Ingeniería en Sistemas', 4),
    ('ISA-21', N'PROGRAMACIÓN IV', N'Ingeniería en Sistemas', 5),
    ('ISA-22', N'SISTEMAS OPERATIVOS', N'Ingeniería en Sistemas', 5),
    ('ISA-23', N'ANÁLISIS Y DISEÑO DE SISTEMAS', N'Ingeniería en Sistemas', 5),
    ('ISA-24', N'MATEMÁTICA FINANCIERA', N'Ingeniería en Sistemas', 5),
    ('ISA-25', N'INVESTIGACIÓN DE OPERACIONES', N'Ingeniería en Sistemas', 6),
    ('ISA-26', N'SISTEMAS DE INFORMACIÓN', N'Ingeniería en Sistemas', 6),
    ('ISA-27', N'REDES Y COMUNICACIÓN DE DATOS', N'Ingeniería en Sistemas', 6),
    ('ISA-28', N'INGENIERÍA Y UTILIZACIÓN DE SOFTWARE', N'Ingeniería en Sistemas', 6),
    ('ISA-29', N'REDES DE COMPUTADORAS', N'Ingeniería en Sistemas', 7),
    ('ISA-30', N'ADMINISTRACIÓN DE PROYECTOS DE SISTEMAS', N'Ingeniería en Sistemas', 7),
    ('ISA-31', N'PROGRAMACIÓN AVANZADA', N'Ingeniería en Sistemas', 7),
    ('ISA-32', N'INSTALACIÓN DE REDES LOCALES', N'Ingeniería en Sistemas', 8),
    ('ISA-33', N'ADMINISTRACIÓN DE RECURSOS DE CENTROS DE INFORMÁTICA', N'Ingeniería en Sistemas', 8),
    ('ISA-34', N'ÉTICA PROFESIONAL', N'Ingeniería en Sistemas', 8),
    ('ISA-35', N'PRUEBA DE GRADO: ANÁLISIS Y DISEÑO DE SISTEMAS', N'Ingeniería en Sistemas', 9),
    ('ISA-36', N'PRUEBA DE GRADO: ANÁLISIS Y DISEÑO DE REDES DE COMUNICACIÓN DE DATOS', N'Ingeniería en Sistemas', 9),
    ('ISA-37', N'PRUEBA DE GRADO: ADMINISTRACIÓN Y CONTROL DE PROYECTOS DE SISTEMAS', N'Ingeniería en Sistemas', 9)
) AS v(CodigoMateria, NombreMateria, Carrera, Bloque)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.Materias AS m
    WHERE m.CodigoMateria = v.CodigoMateria
);
GO

-- 5. COMPROBACIÓN DE LA BASE (NO CAMBIA INFORMACIÓN).
SELECT DB_NAME() AS BaseDeDatos;
SELECT name AS Tabla FROM sys.tables WHERE schema_id = SCHEMA_ID(N'dbo') ORDER BY name;
SELECT (SELECT COUNT(*) FROM dbo.Materias) AS Materias,
       (SELECT COUNT(*) FROM dbo.Estudiantes) AS Estudiantes,
       (SELECT COUNT(*) FROM dbo.Calificaciones) AS Calificaciones;
GO
