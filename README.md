# ApiRestWorldGaming

API RESTful para la gestión de usuarios desarrollada en ASP.NET Core.

## Características principales
- CRUD de usuarios (crear, leer, actualizar, eliminar)
- Validación de datos y tokens
- Middlewares personalizados para manejo de excepciones y rate limiting
- Autenticación por token (Bearer)
- Documentación interactiva con Swagger

## Estructura del proyecto
```
├── Controllers/           # Controladores de la API
├── Extensions/            # Métodos de extensión para servicios
├── Middlewares/           # Middlewares personalizados (excepciones, rate limiting, token)
├── Models/                # Modelos de datos
├── Services/              # Lógica de negocio y validaciones
├── Validators/            # Validadores de entidades
├── Program.cs             # Configuración principal de la aplicación
├── appsettings.json       # Configuración de la aplicación
└── README.md              # Este archivo
```

## Requisitos
- .NET 6 o superior

## Instalación
1. Clona el repositorio:
   ```bash
   git clone <url-del-repositorio>
   ```
2. Restaura los paquetes:
   ```bash
   dotnet restore
   ```
3. Ejecuta la aplicación:
   ```bash
   dotnet run
   ```

## Uso de la API
La API expone endpoints para gestionar usuarios bajo la ruta `/api/usuarios`.

### Ejemplo de endpoints:
- `GET /api/usuarios` — Lista todos los usuarios
- `GET /api/usuarios/{id}` — Obtiene un usuario por ID
- `POST /api/usuarios` — Crea un nuevo usuario
- `PUT /api/usuarios/{id}` — Actualiza un usuario existente
- `DELETE /api/usuarios/{id}` — Elimina un usuario

### Servicio Dinámico
La API también incluye un servicio dinámico que permite operaciones CRUD genéricas sobre diferentes tipos de entidades.

#### Endpoints del Servicio Dinámico:
- `POST /api/dynamic/upsert` — Operación upsert genérica
- `POST /api/dynamic/upsertTyped` — Operación upsert con modelos tipados
- `POST /api/dynamic/getDinamyc` — Consulta dinámica con filtros
- `DELETE /api/dynamic/delete` — Eliminación dinámica
- `GET /api/dynamic/info` — Información del servicio
- `GET /api/dynamic/info/extended` — Información extendida del servicio
- `GET /api/dynamic/cache/stats` — Estadísticas del cache
- `POST /api/dynamic/cache/clear` — Limpiar cache

#### Ejemplo de uso del Upsert Tipado:
```json
POST /api/dynamic/upsertTyped
{
  "entityType": "usuario",
  "data": {
    "nombre": "Juan Pérez",
    "email": "juan@example.com",
    "rol": "usuario"
  },
  "operation": "create"
}
```

El método `UpsertAsync<T>` proporciona las siguientes ventajas:
- **Tipado fuerte**: Los datos se validan contra el tipo específico de la entidad
- **Mejor rendimiento**: Evita conversiones innecesarias de tipos
- **IntelliSense**: Mejor soporte en el IDE para autocompletado
- **Validación en tiempo de compilación**: Errores detectados antes de la ejecución

## Autenticación
La API requiere un token válido en el header `Authorization` para acceder a los endpoints protegidos.

- Formato del header:
  ```
  Authorization: Bearer <token>
  ```
- Tokens válidos de ejemplo (para pruebas):
  - `12345`
  - `abcdef`
  - `token-seguro`

## Probar la API con Swagger
1. Ejecuta la aplicación y abre tu navegador en:
   - [http://localhost:5294/swagger](http://localhost:5294/swagger)
2. Haz clic en el botón **"Authorize"** en la parte superior derecha.
3. Ingresa el token en el formato:
   ```
   Bearer 12345
   ```
4. Ahora puedes probar todos los endpoints protegidos directamente desde Swagger.

## Personalización
- Puedes modificar los tokens válidos en el archivo `TokenValidationMiddleware.cs`.
- Los límites de rate limiting y concurrencia se configuran en los middlewares correspondientes.

## Notas
- El proyecto incluye middlewares para manejo global de excepciones y diferentes estrategias de rate limiting (Fixed Window, Sliding Window, Token Bucket, Concurrency).
- Para producción, se recomienda implementar autenticación JWT y almacenamiento persistente.

## Configuración de la Conexión a la Base de Datos

Para que la aplicación se conecte a la base de datos `DoraDB` utilizando la `LibraryDBApi.dll`, sigue los siguientes pasos:

1.  **Añadir la referencia a la DLL:**
    Abre el archivo `ApiRestDORA.csproj` y añade la siguiente referencia dentro de la sección `<ItemGroup>`:
    ```xml
    <Reference Include="LibraryDBApi">
        <HintPath>Path\To\Your\LibraryDBApi.dll</HintPath>
    </Reference>
    ```
    Asegúrate de reemplazar `Path\To\Your\LibraryDBApi.dll` con la ruta real donde se encuentra tu archivo `LibraryDBApi.dll`.

2.  **Configurar la cadena de conexión:**
    Abre el archivo `appsettings.json` y añade la sección `ConnectionStrings` con la cadena de conexión para tu base de datos. Por ejemplo, si usas SQL Server y autenticación integrada con LocalDB o una instancia específica:
    ```json
    "ConnectionStrings": {
      "DoraDBConnection": "Server=Server\\SqlServer;Database=NombreDB;Integrated Security=True;TrustServerCertificate=True;"
      //"DoraDBConnection": "Server=(localdb)\\MSSQLLocalDB;Database=DoraDB;Integrated Security=True;TrustServerCertificate=True;" // Para LocalDB
      //"DoraDBConnection": "Server=localhost;Database=DoraDB;User ID=DoraAppUser;Password=TestPassword123!;TrustServerCertificate=True;" // Para usuario SQL Server
    },
    ```
    Ajusta `Server` a tu servidor SQL Server, `Database` al nombre de tu base de datos, y las credenciales si no usas autenticación integrada.
    **Nota Importante:** Para la conexión, se recomienda encarecidamente crear un usuario de SQL Server dedicado (por ejemplo, `DoraAppUser`) en lugar de depender de la autenticación de Windows (`dbo`), ya que esta última puede presentar problemas de permisos en algunos entornos, especialmente con servicios web.
    Si usas autenticación SQL Server, asegúrate de haber creado el usuario `UserDB` (o el nombre que elijas) en SQL Server y asignarle permisos adecuados para la base de datos `NombreDB`. Los permisos recomendados incluyen:
    -   `db_datareader`
    -   `db_datawriter`
    -   `db_owner` (para desarrollo, si no funciona con los anteriores, puede ser necesario para procedimientos almacenados).
    Además, la instancia de SQL Server debe estar configurada para "Modo de autenticación de SQL Server y Windows".

3.  **Configurar la inyección de dependencia del servicio de datos:**
    Abre el archivo `Extensions/ServiceCollectionExtensions.cs` y asegúrate de que el `DataService` esté registrado. Si no lo está, añade la siguiente línea dentro del método `AddApplicationServices`:
    ```csharp
    services.AddScoped<Interface, Servicio>();
    ```

4.  **Limpiar y Reconstruir el Proyecto:**
    Después de realizar los cambios, es crucial limpiar y reconstruir el proyecto para asegurar que la nueva referencia y configuración sean tomadas en cuenta. Puedes hacerlo ejecutando en la terminal:
    ```bash
    dotnet clean
    dotnet build
    ```
    O usando las opciones de "Clean" y "Rebuild" en tu IDE (Visual Studio, VS Code, etc.).

---

**Desarrollado por:** Daniel M. 