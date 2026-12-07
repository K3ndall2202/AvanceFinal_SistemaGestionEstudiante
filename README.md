# AvanceFinal_SistemaGestionEstudiante
# Sistema de Gestión de Estudiantes — Avance Final

## Información general

**Universidad:** Universidad Internacional San Isidro Labrador (UISIL)

**Carrera:** Ingeniería en Sistemas de Información

**Curso:** ISB-13 Programación II

**Estudiante:** Kendall Campos Obregón

**Profesor:** Ing. Joshua Granados Loría

**Fecha de entrega:** 8 de diciembre de 2026

## Descripción del proyecto

El Sistema de Gestión de Estudiantes es una aplicación de escritorio desarrollada en C# mediante Windows Forms. Su propósito es facilitar el registro, la administración y la consulta de información académica de estudiantes universitarios.

El sistema permite administrar estudiantes y materias, ingresar calificaciones manualmente, consultar reportes académicos y buscar información de estudiantes. Los datos se almacenan en una base de datos SQL Server, lo que permite conservar los registros después de cerrar el programa.

## Objetivo del proyecto

Desarrollar una aplicación de escritorio que permita gestionar información de estudiantes, materias y calificaciones, aplicando programación orientada a objetos, validaciones de datos, organización del código y conexión con una base de datos relacional.

## Tecnologías utilizadas

- **Lenguaje de programación:** C#.
- **Interfaz gráfica:** Windows Forms.
- **Framework:** .NET 8.
- **Entorno de desarrollo:** Microsoft Visual Studio.
- **Base de datos:** Microsoft SQL Server Express.
- **Administración de base de datos:** SQL Server Management Studio.
- **Conexión con la base de datos:** Microsoft.Data.SqlClient 5.2.2.
- **Control de versiones:** Git y GitHub.

## Funcionalidades del sistema

**Inicio:** presenta el menú principal para acceder a los diferentes apartados.

**Estudiantes:** permite registrar, consultar, modificar y eliminar información de estudiantes.

**Materias:** permite administrar las asignaturas y sus respectivos bloques académicos.

**Asignar notas:** permite seleccionar un estudiante y una materia para ingresar manualmente una calificación entre 0 y 100.

**Reportes:** permite consultar información académica, promedios y resultados de las calificaciones.

**Buscar estudiante:** permite localizar estudiantes y consultar su información académica e historial de materias.

Las calificaciones iguales o superiores a 70 se consideran aprobadas. Las inferiores a 70 se consideran reprobadas.

## Requisitos para ejecutar el programa

Para utilizar el sistema se necesita:

- Una computadora con Windows.
- Visual Studio con las herramientas de desarrollo de escritorio .NET.
- .NET 8.
- SQL Server Express.
- SQL Server Management Studio.
- Acceso a la base de datos mediante autenticación de Windows.
- Los archivos completos del proyecto.

## Instalación y configuración de la base de datos

1. Abrir SQL Server Management Studio.
2. Conectarse a la instancia correspondiente de SQL Server.
3. Abrir el archivo `BD_GestionEstudiantes_AvanceFinal.sql`, ubicado en la carpeta `SQL` del proyecto.
4. Ejecutar el script para crear la base de datos.
5. Verificar que exista `BD_GestionEstudiantes_AvanceFinal`.
6. Comprobar que se hayan creado las tablas `Estudiantes`, `Materias` y `Calificaciones`.

La base de datos contiene un catálogo inicial de 37 materias distribuidas en nueve bloques académicos.

El script no registra estudiantes ni calificaciones automáticamente. Estos datos se ingresan desde el programa.

## Instrucciones para ejecutar el programa

1. Descargar los archivos del repositorio.
2. Abrir la solución `AvanceFinal_SistemaGestionEstudiante.sln` en Visual Studio.
3. Restaurar los paquetes NuGet si Visual Studio lo solicita.
4. Verificar que SQL Server esté funcionando.
5. Abrir el archivo `Data/Db.cs` y comprobar que el nombre del servidor corresponda con el de la computadora.
6. Ejecutar el programa mediante el botón **Iniciar** de Visual Studio.
7. Utilizar el menú principal para acceder a las funciones del sistema.

La conexión está configurada inicialmente para el servidor `localhost\SQLEXPRESS` y la base de datos `BD_GestionEstudiantes_AvanceFinal`.

Si la computadora utiliza otro nombre de servidor, debe modificarse la configuración correspondiente en `Data/Db.cs`.

## Credenciales de acceso

El sistema no requiere un usuario ni una contraseña propios para iniciar sesión. La conexión con SQL Server utiliza autenticación integrada de Windows.

## Estructura general del proyecto

El proyecto está organizado en las siguientes carpetas y archivos:

- **Forms:** contiene los formularios y controles de la interfaz gráfica.
- **Data:** contiene la conexión y las operaciones con SQL Server.
- **Models:** contiene las clases que representan estudiantes, materias y calificaciones.
- **SQL:** contiene el archivo necesario para crear la base de datos.
- **Program.cs:** contiene el punto de inicio de la aplicación.
- **AvanceFinal_SistemaGestionEstudiante.sln:** permite abrir la solución completa en Visual Studio.

Esta organización permite separar las responsabilidades de los distintos componentes del programa.

## Herramientas adicionales utilizadas

Se utilizaron Visual Studio para desarrollar la aplicación, SQL Server Management Studio para administrar la base de datos y GitHub para almacenar el proyecto y mantener un historial de versiones.

## Declaración del uso de inteligencia artificial

Durante el desarrollo del proyecto se utilizó **ChatGPT, de OpenAI**, como herramienta de apoyo.

La herramienta se empleó para organizar ideas, proponer diseños de interfaz, apoyar la elaboración y revisión de código C# y SQL, explicar errores y colaborar en la preparación de la documentación técnica y de usuario.

El apoyo incluyó componentes de programación, configuración de la base de datos y redacción de los manuales.

Como parte de las comprobaciones realizadas, se verificó el inicio del sistema, la conexión con SQL Server y la conservación de un estudiante registrado después de cerrar y volver a abrir el programa. Las demás funciones deben comprobarse durante las pruebas finales.

El estudiante es responsable de revisar, comprender y explicar el funcionamiento del proyecto, así como de validar y modificar el código y la documentación que presente en la entrega.

## Documentación

El proyecto cuenta con los siguientes documentos:

- Manual técnico del Sistema de Gestión de Estudiantes.
- Manual de usuario del Sistema de Gestión de Estudiantes.

Ambos documentos describen la estructura técnica y el funcionamiento de la aplicación.
