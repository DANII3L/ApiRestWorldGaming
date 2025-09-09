# Sistema de Almacenamiento de Imágenes

Este proyecto incluye un sistema completo para manejar imágenes con soporte para almacenamiento local (desarrollo) y Azure Blob Storage (producción).

## 🚀 Características

- ✅ **Múltiples opciones de almacenamiento**: Local y Azure Blob Storage
- ✅ **Validación de archivos**: Tipo, tamaño y formato
- ✅ **Nombres únicos**: Generación automática de nombres únicos
- ✅ **Gestión de contenedores**: Organización por carpetas/contenedores
- ✅ **Optimización**: Headers de cache y configuración de acceso
- ✅ **Logging**: Registro completo de operaciones
- ✅ **Manejo de errores**: Respuestas consistentes y descriptivas

## 📋 Configuración

### 1. Configuración en appsettings.json

```json
{
  "Storage": {
    "Type": "Local", // "Local" o "Azure"
    "LocalStorage": {
      "UploadPath": "wwwroot/uploads",
      "BaseUrl": "/uploads"
    },
    "AzureStorage": {
      "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=yourstorageaccount;AccountKey=yourstoragekey;EndpointSuffix=core.windows.net"
    }
  }
}
```

### 2. Para Azure Blob Storage

1. Crea una cuenta de Azure Storage
2. Obtén la connection string
3. Cambia `"Type": "Azure"` en la configuración
4. Actualiza la connection string

## 🔧 Uso

### Endpoints disponibles

#### Subir una imagen
```http
POST /api/image/upload
Content-Type: multipart/form-data

file: [archivo de imagen]
container: equipos (opcional)
```

#### Subir múltiples imágenes
```http
POST /api/image/upload-multiple
Content-Type: multipart/form-data

files: [archivos de imagen]
container: equipos (opcional)
```

#### Eliminar imagen
```http
DELETE /api/image/delete?imageUrl={url}&container=equipos
```

#### Verificar existencia
```http
GET /api/image/exists?imageName={nombre}&container=equipos
```

### Ejemplo de uso en controladores

```csharp
[HttpPost]
public async Task<ActionResult<ApiResponse<EquipoDto>>> CrearEquipo(
    [FromForm] EquipoCreateDto equipo, 
    IFormFile? imagen = null)
{
    // Subir imagen si se proporciona
    if (imagen != null)
    {
        var imageUrl = await _storageService.UploadImageAsync(imagen, "equipos");
        equipo.ImagenUrl = imageUrl;
    }
    
    // Guardar en BD...
}
```

## 📁 Estructura de archivos

```
Services/
├── Interface/
│   └── IStorageService.cs          # Interfaz del servicio
├── AzureStorageService.cs          # Implementación Azure
└── LocalStorageService.cs          # Implementación local

Controllers/
├── ImageController.cs              # Controlador de imágenes
└── EquipoController.cs             # Ejemplo de uso

Models/
├── Equipo.cs                       # Modelo con imagen
└── Dtos/
    └── EquipoDto.cs                # DTOs
```

## 🔒 Validaciones

### Tipos de archivo permitidos
- JPG/JPEG
- PNG
- GIF
- WebP

### Límites
- **Tamaño máximo**: 5MB por archivo
- **Múltiples archivos**: Máximo 10 por lote

### Nombres de archivo
- Se generan automáticamente con timestamp y GUID
- Se limpian caracteres especiales
- Formato: `nombre_YYYYMMDD_HHMMSS_xxxxxxxx.ext`

## 🚀 Migración a producción

### 1. Configurar Azure Storage
```json
{
  "Storage": {
    "Type": "Azure",
    "AzureStorage": {
      "ConnectionString": "tu_connection_string_aqui"
    }
  }
}
```

### 2. Crear contenedores en Azure
- `images` (general)
- `equipos` (específico)
- `usuarios` (perfiles)
- etc.

### 3. Configurar CORS (si es necesario)
```csharp
// En Azure Portal o programáticamente
var corsRule = new BlobCorsRule
{
    AllowedOrigins = { "*" },
    AllowedMethods = { "GET", "POST", "PUT", "DELETE" },
    AllowedHeaders = { "*" },
    ExposedHeaders = { "*" },
    MaxAgeInSeconds = 86400
};
```

## 📊 Ventajas de cada opción

### Almacenamiento Local
**✅ Ventajas:**
- Fácil de implementar
- Sin costos adicionales
- Control total

**❌ Desventajas:**
- No escalable
- Backup manual
- Problemas con múltiples servidores

### Azure Blob Storage
**✅ Ventajas:**
- Altamente escalable
- CDN incluido
- Backup automático
- Alta disponibilidad
- Optimización automática

**❌ Desventajas:**
- Costos adicionales
- Configuración inicial más compleja

## 🔧 Personalización

### Agregar nuevos tipos de archivo
```csharp
private bool IsValidImageFile(IFormFile file)
{
    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
    var allowedMimeTypes = new[] { 
        "image/jpeg", 
        "image/png", 
        "image/gif", 
        "image/webp",
        "image/bmp"
    };
    // ...
}
```

### Cambiar límites de tamaño
```csharp
// En el servicio
if (file.Length > 10 * 1024 * 1024) // 10MB
    throw new ArgumentException("File size exceeds 10MB limit.");
```

### Agregar compresión
```csharp
// Usar System.Drawing o ImageSharp para comprimir
using var image = Image.Load(file.OpenReadStream());
image.Mutate(x => x.Resize(800, 600)); // Redimensionar
```

## 🐛 Troubleshooting

### Error: "Azure Storage connection string is not configured"
- Verifica que la connection string esté en appsettings.json
- Asegúrate de que `"Type": "Azure"` esté configurado

### Error: "File size exceeds limit"
- Verifica el tamaño del archivo (máximo 5MB)
- Considera comprimir la imagen antes de subir

### Error: "Invalid image file type"
- Verifica que el archivo sea una imagen válida
- Asegúrate de que la extensión esté en la lista permitida

### Imágenes no se muestran (almacenamiento local)
- Verifica que el directorio `wwwroot/uploads` exista
- Asegúrate de que el servidor web tenga permisos de lectura

## 📝 Notas importantes

1. **Seguridad**: Siempre valida los archivos en el servidor
2. **Backup**: Configura backups automáticos para Azure Storage
3. **CDN**: Considera usar Azure CDN para mejor rendimiento
4. **Monitoreo**: Implementa logging para monitorear el uso
5. **Costos**: Monitorea los costos de Azure Storage

## 🔗 Enlaces útiles

- [Azure Blob Storage Documentation](https://docs.microsoft.com/en-us/azure/storage/blobs/)
- [Azure Storage Pricing](https://azure.microsoft.com/en-us/pricing/details/storage/)
- [Image Optimization Best Practices](https://web.dev/fast/#optimize-your-images)
