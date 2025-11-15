# TennisApp

## Descripción
TennisApp es una API REST desarrollada en .NET 8 que permite gestionar información de jugadores de tenis. Esta aplicación está diseñada como una API de prueba local, ideal para desarrollo y testing de funcionalidades relacionadas con la gestión de datos de jugadores.

## Características
- **Gestión de Jugadores**: Operaciones CRUD (Crear, Leer, Actualizar, Eliminar) para jugadores de tenis.
- **Documentación Interactiva**: Integración con Swagger para explorar y probar los endpoints de la API.
- **Base de Datos Local**: Utiliza SQL Server LocalDB para almacenamiento de datos en entorno de desarrollo.

## Tecnologías y Paquetes Utilizados
- **.NET 8**: Framework principal para el desarrollo de la aplicación.
- **Entity Framework Core**: ORM para el acceso a datos.
  - `Microsoft.EntityFrameworkCore` (v8.0.10)
  - `Microsoft.EntityFrameworkCore.SqlServer` (v8.0.10)
  - `Microsoft.EntityFrameworkCore.Tools` (v8.0.10)
- **ASP.NET Core**: Para la construcción de la API web.
  - `Microsoft.AspNetCore.OpenApi` (v8.0.22)
- **Swagger**: Para la documentación de la API.
  - `Swashbuckle.AspNetCore` (v6.6.2)
- **Arquitectura**: Separación en capas (Domain, Application, Infrastructure, Api) siguiendo principios de Clean Architecture.

## Instalación y Configuración
1. **Requisitos Previos**:
   - .NET 8 SDK instalado.
   - SQL Server LocalDB (incluido con Visual Studio o instalable por separado).

2. **Clonar el Repositorio**:
   ```
   git clone <url-del-repositorio>
   cd TennisApp
   ```

3. **Restaurar Paquetes**:
   ```
   dotnet restore
   ```

4. **Construir la Aplicación**:
   ```
   dotnet build
   ```

5. **Ejecutar Migraciones de Base de Datos** (si es necesario):
   ```
   dotnet ef database update --project TennisApp.Infrastructure --startup-project TennisApp.Api
   ```

6. **Ejecutar la Aplicación**:
   ```
   dotnet run --project TennisApp.Api
   ```

   La API estará disponible en `https://localhost:5001` (o el puerto configurado en `launchSettings.json`).

## Uso
Una vez ejecutada la aplicación, puedes acceder a la documentación interactiva de Swagger en `https://localhost:5001/swagger`.

### Endpoints Principales
- **GET /api/players**: Obtiene la lista de todos los jugadores.
- **GET /api/players/{id}**: Obtiene un jugador específico por ID.
- **POST /api/players**: Crea un nuevo jugador.
- **PUT /api/players/{id}**: Actualiza un jugador existente.
- **DELETE /api/players/{id}**: Elimina un jugador por ID.

### Ejemplo de Solicitud
Para crear un nuevo jugador, envía una solicitud POST a `/api/players` con el siguiente JSON:
```json
{
  "name": "Nombre del Jugador",
  "country": "País",
  "ranking": 1
}
```

## Estructura del Proyecto
- **TennisApp.Api**: Proyecto de la API web con controladores.
- **TennisApp.Application**: Lógica de aplicación y servicios.
- **TennisApp.Domain**: Entidades y interfaces del dominio.
- **TennisApp.Infrastructure**: Acceso a datos y configuración de base de datos.

## Contribución
Si deseas contribuir al proyecto, por favor crea un issue o envía un pull request con tus mejoras.

## Licencia
Este proyecto es de uso educativo y de prueba. Ajusta la licencia según sea necesario.