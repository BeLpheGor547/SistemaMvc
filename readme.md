# SistemaPrueba
# Ejemplo

Proyecto de gestión escolar desarrollado con **ASP.NET Core Razor Pages** (.NET 8).

## Descripción

Esta aplicación permite la administración de alumnos,Docente, matrículas, grados, secciones y periodos escolares. Incluye funcionalidades de alta, edición, eliminación, filtrado y paginación de registros, así como relaciones entre entidades principales.

## Características principales

- CRUD completo para Alumnos y Matrículas.
- Filtros avanzados y paginación en los listados.
- Gestión de Grados, Secciones, Periodos y Sexo.
- Validaciones con DataAnnotations.
- Vistas Razor Pages con Bootstrap para una interfaz moderna.
- Uso de Entity Framework Core para acceso a datos y migraciones.

## Requisitos

- .NET 8 SDK
- SQL Server (o base de datos compatible)
- Visual Studio 2022 o superior

## Instalación

1. **Clona el repositorio:**
2. **Restaura los paquetes NuGet:**
3. **Configura la cadena de conexión** en `appsettings.json` según tu entorno de base de datos.

4. **Aplica las migraciones para crear la base de datos:**

	## Ejecución

	Para ejecutar el proyecto desde la terminal:

	O desde Visual Studio, presiona **F5**.

	## Estructura del proyecto

	- **Controllers/**: Controladores para la lógica de negocio y endpoints.
	- **Models/**: Modelos de datos y ViewModels.
	- **Views/**: Vistas Razor Pages para la interfaz de usuario.
	- **Data/AppDbContext.cs**: Contexto de Entity Framework Core.
	- **Migrations/**: Migraciones de la base de datos.
	- **Infrastructure/**: Utilidades como paginación.

	## Funcionalidades

	- Alta, edición, consulta y eliminación de alumnos, docentes y matrículas.
	- Filtros por nombre, fechas, sexo, grado, sección y periodo.
	- Paginación de resultados.
	- Validaciones y mensajes de error amigables.
	- Interfaz responsive con Bootstrap.

	## Notas

	- para modificar los modelos, se ejecuta nuevas migraciones:
# SistemaWebEscolar
# ProyectoWebEscolar
# SistemaMvc
