# Configuración de Azure Blob Storage

Esta guía te ayudará a configurar Azure Blob Storage para el almacenamiento de imágenes en tu aplicación.

## 🚀 **Paso 1: Crear una cuenta de Azure Storage**

### **Desde Azure Portal:**

1. **Accede a Azure Portal:**
   - Ve a [portal.azure.com](https://portal.azure.com)
   - Inicia sesión con tu cuenta

2. **Crear Storage Account:**
   - Busca "Storage accounts" en la barra de búsqueda
   - Haz clic en "Create" (Crear)
   - Completa la información:
     - **Subscription:** Tu suscripción
     - **Resource group:** Crea uno nuevo o usa existente
     - **Storage account name:** `worldgamingstorage` (debe ser único globalmente)
     - **Location:** Región más cercana a tus usuarios
     - **Performance:** Standard
     - **Redundancy:** LRS (Local Redundant Storage)

3. **Configuración avanzada:**
   - **Secure transfer required:** Enabled
   - **Blob public access:** Enabled
   - **Hierarchical namespace:** Disabled

4. **Revisar y crear:**
   - Revisa la configuración
   - Haz clic en "Create"

## 🔑 **Paso 2: Obtener la Connection String**

1. **Accede a tu Storage Account:**
   - Ve a tu Storage Account creada
   - En el menú izquierdo, busca "Access keys"

2. **Copiar la connection string:**
   - Haz clic en "Show" junto a "Connection string"
   - Copia la connection string completa

3. **Actualizar appsettings.json:**
   ```json
   {
     "Storage": {
       "Type": "Azure",
       "AzureStorage": {
         "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=worldgamingstorage;AccountKey=pGualyMVW9tAfytmWzsZhTjAo0fEflYh19cJnWPJXUfVcmPIiUwslfgr+UCaDqm1KozLYsLaFR8T+ASty1PLbw==;EndpointSuffix=core.windows.net"
       }
     }
   }
   ```

## 📁 **Paso 3: Crear Contenedores**

### **Opción A: Desde Azure Portal (Manual)**

1. **Accede a Blob Service:**
   - En tu Storage Account, haz clic en "Containers"
   - Haz clic en "+ Container"

2. **Crear contenedores:**
   ```
   Nombre: images
   Nivel de acceso público: Blob (lectura anónima para blobs únicamente)
   
   Nombre: equipos-logos
   Nivel de acceso público: Blob
   
   Nombre: equipos-imagenes
   Nivel de acceso público: Blob
   
   Nombre: usuarios-perfiles
   Nivel de acceso público: Blob
   
   Nombre: torneos-banners
   Nivel de acceso público: Blob
   
   Nombre: noticias-imagenes
   Nivel de acceso público: Blob
   ```

### **Opción B: Script de PowerShell (Automático)**

1. **Instalar Azure PowerShell:**
   ```powershell
   Install-Module -Name Az -AllowClobber -Force
   ```

2. **Ejecutar el script:**
   ```powershell
   .\Scripts\CreateAzureContainers.ps1 -StorageAccountName "worldgamingstorage" -ResourceGroupName "tu-resource-group"
   ```

### **Opción C: Desde tu aplicación (Automático)**

1. **Cambiar configuración a Azure:**
   ```json
   {
     "Storage": {
       "Type": "Azure"
     }
   }
   ```

2. **Ejecutar el endpoint de inicialización:**
   ```http
   POST /api/azurestorage/initialize
   ```

## 🔧 **Paso 4: Configurar CORS (Opcional)**

Si tu aplicación web necesita acceder directamente a las imágenes:

1. **En Azure Portal:**
   - Ve a tu Storage Account
   - Busca "CORS" en el menú izquierdo
   - Haz clic en "Add"

2. **Configurar CORS:**
   ```
   Allowed origins: *
   Allowed methods: GET, POST, PUT, DELETE
   Allowed headers: *
   Exposed headers: *
   Max age in seconds: 86400
   ```

## 📊 **Estructura de Contenedores**

```
worldgamingstorage.blob.core.windows.net/
├── images/                    # Imágenes generales
├── equipos-logos/            # Logos de equipos
├── equipos-imagenes/         # Imágenes principales de equipos
├── usuarios-perfiles/        # Fotos de perfil de usuarios
├── torneos-banners/          # Banners de torneos
└── noticias-imagenes/        # Imágenes de noticias
```

## 🧪 **Paso 5: Probar la Configuración**

### **1. Probar subida de imagen:**
```http
POST /api/image/upload
Content-Type: multipart/form-data

file: [archivo de imagen]
container: images
```

### **2. Probar creación de equipo con imágenes:**
```http
POST /api/equipo
Content-Type: multipart/form-data

equipo: {"nombre": "Mi Equipo", "creadorId": 1}
logo: [archivo del logo]
imagen: [archivo de imagen]
```

### **3. Verificar contenedores:**
```http
GET /api/azurestorage/containers
```

## 💰 **Costos y Optimización**

### **Costos típicos (por mes):**
- **Storage:** ~$0.0184 por GB
- **Transactions:** ~$0.004 por 10,000 transacciones
- **Bandwidth:** ~$0.087 por GB (salida)

### **Optimizaciones recomendadas:**

1. **Usar Azure CDN:**
   - Mejora el rendimiento
   - Reduce costos de bandwidth

2. **Configurar Lifecycle Management:**
   - Mover archivos antiguos a Cool/Archive tier
   - Eliminar archivos no utilizados

3. **Comprimir imágenes:**
   - Usar formatos optimizados (WebP)
   - Redimensionar antes de subir

## 🔒 **Seguridad**

### **Buenas prácticas:**

1. **Usar SAS Tokens para acceso temporal**
2. **Configurar Network Rules**
3. **Habilitar Soft Delete**
4. **Configurar Backup automático**

### **Configurar Network Rules:**
```json
{
  "Storage": {
    "AzureStorage": {
      "ConnectionString": "tu_connection_string",
      "NetworkRules": {
        "DefaultAction": "Deny",
        "IpRules": [
          {
            "IpAddressOrRange": "tu_ip_publica"
          }
        ]
      }
    }
  }
}
```

## 🐛 **Troubleshooting**

### **Error: "Azure Storage connection string is not configured"**
- Verifica que la connection string esté en appsettings.json
- Asegúrate de que `"Type": "Azure"` esté configurado

### **Error: "Container not found"**
- Ejecuta el endpoint de inicialización: `POST /api/azurestorage/initialize`
- Verifica que los contenedores existan en Azure Portal

### **Error: "Access denied"**
- Verifica que la cuenta tenga permisos de lectura/escritura
- Revisa las Network Rules si están configuradas

### **Error: "CORS policy"**
- Configura CORS en Azure Portal
- Verifica que los orígenes estén permitidos

## 📝 **Comandos útiles**

### **Listar contenedores:**
```http
GET /api/azurestorage/containers
```

### **Inicializar contenedores:**
```http
POST /api/azurestorage/initialize
```

### **Eliminar contenedor:**
```http
DELETE /api/azurestorage/containers/{containerName}
```

## 🔗 **Enlaces útiles**

- [Azure Storage Documentation](https://docs.microsoft.com/en-us/azure/storage/)
- [Azure Storage Pricing](https://azure.microsoft.com/en-us/pricing/details/storage/)
- [Azure Storage Best Practices](https://docs.microsoft.com/en-us/azure/storage/common/storage-best-practices)
- [Azure CDN Documentation](https://docs.microsoft.com/en-us/azure/cdn/)
