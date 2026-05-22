# 🛒 ECommerce - .NET 8

Sistema de gestión de eCommerce con Arquitectura Limpia implementada en .NET 8.

## ¿Qué hace este sistema?

Este es un **API REST de eCommerce** que permite:

- **Gestionar productos**: Crear, actualizar, eliminar y consultar productos
- **Organizar categorías**: Clasificar productos por categorías
- **Autenticación segura**: Registro e inicio de sesión con JWT
- **Control de acceso**: Endpoints protegidos con autenticación
- **Base de datos**: Almacenamiento persistente en SQL Server

## Requisitos previos

Antes de ejecutar el sistema, necesitas tener instalado:

| Requisito | Versión Mínima |
|-----------|--------------------|
| .NET SDK | 8.0 |
| SQL Server | LocalDB o SQLEXPRESS |
| Git | Cualquiera |

Verifica la instalación:
```bash
dotnet --version
```

## ¿Cómo ejecutar el sistema?

### 1. Descargar el proyecto
```bash
git clone <url-repositorio>
cd ECommerce
```

### 2. Restaurar dependencias
```bash
dotnet restore
```

### 3. Configurar la base de datos

Edita `src/ECommerce.API/appsettings.json` y verifica la cadena de conexión:

**Para LocalDB:**
```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ECommerceDb;Trusted_Connection=true;"
```

**Para SQL Server Express:**
```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=ECommerceDb;Trusted_Connection=true;TrustServerCertificate=true;"
```

### 4. Crear la base de datos
```bash
cd src/ECommerce.API
dotnet ef database update
```

### 5. Ejecutar la aplicación
```bash
dotnet run
```

Verás:
```
Now listening on: https://localhost:7123
Now listening on: http://localhost:5000
```

### 6. Acceder a la aplicación

Abre en tu navegador:
- **API**: `https://localhost:7123`
- **Documentación (Swagger)**: `https://localhost:7123/swagger`

## Estructura del proyecto

```
ECommerce/
├── src/
│   ├── ECommerce.Domain/         # Lógica de negocio
│   ├── ECommerce.Application/    # Servicios y DTOs
│   ├── ECommerce.Infrastructure/ # Base de datos y repositorios
│   └── ECommerce.API/            # Endpoints REST
└── ECommerce.sln
```

## Endpoints principales

### Autenticación
- `POST /api/auth/register` - Registrarse
- `POST /api/auth/login` - Iniciar sesión

### Productos
- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear producto (requiere autenticación)
- `PUT /api/products/{id}` - Actualizar producto (requiere autenticación)
- `DELETE /api/products/{id}` - Eliminar producto (requiere autenticación)

### Categorías
- `GET /api/categories` - Obtener todas las categorías
- `GET /api/categories/{id}` - Obtener categoría por ID
- `POST /api/categories` - Crear categoría (requiere autenticación)
- `PUT /api/categories/{id}` - Actualizar categoría (requiere autenticación)
- `DELETE /api/categories/{id}` - Eliminar categoría (requiere autenticación)

---

