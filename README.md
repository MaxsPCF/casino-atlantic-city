# Casino Atlantic City — Sistema de Carga Masiva

Sistema de microservicios para procesamiento asíncrono de archivos Excel con notificaciones por correo.

---

## Arquitectura

```
React (3000) → API Gateway (5000) → Auth Service (5001)
                                  → Control Service (5002) → RabbitMQ → BulkLoad Service (5003)
                                                                       → Notification Service (5004) → Email
                Control / BulkLoad ↔ SeaweedFS (8888)
                Control / BulkLoad ↔ SQL Server (1433)
```

## Stack Tecnológico

| Capa           | Tecnología                                |
| -------------- | ----------------------------------------- |
| Backend        | .NET 9, Clean Architecture, CQRS, MediatR |
| ORM            | Dapper + Stored Procedures                |
| Base de datos  | SQL Server 2022                           |
| Mensajería     | RabbitMQ 3.13                             |
| Almacenamiento | SeaweedFS                                 |
| Email          | MailKit                                   |
| Resiliencia    | Polly (Retry + Circuit Breaker)           |
| Rate Limiting  | ASP.NET Core built-in                     |
| Logging        | Serilog (structured)                      |
| Frontend       | React 18 + Vite                           |
| Proxy          | YARP (API Gateway)                        |
| Contenedores   | Docker + docker-compose                   |

---

## Inicio Rápido

### Prerequisitos

- Docker Desktop 4.x+
- docker-compose v2+

### 1. Clonar repositorio

```bash
git clone https://github.com/MaxsPCF/casino-atlantic-city.git
cd casino-atlantic-city
```

### 2. Configurar variables de entorno

```bash
cp .env.example .env
# Editar .env con tus credenciales SMTP
```

### 3. Levantar todos los servicios

```bash
docker-compose up --build -d
```

### 4. Verificar servicios

```bash
docker-compose ps
```

### 5. Acceder a la aplicación

| Servicio                | URL                                       |
| ----------------------- | ----------------------------------------- |
| Frontend React          | http://localhost:3000                     |
| API Gateway             | http://localhost:5000/health              |
| Auth Service Swagger    | http://localhost:5001/swagger             |
| Control Service Swagger | http://localhost:5002/swagger             |
| RabbitMQ Management     | http://localhost:15672 (casino/casino123) |
| SeaweedFS Master        | http://localhost:9333                     |

---

## Credenciales de prueba

### Nota:

para cargar los usuarios de prueba ejecuta el servicio `CargainicialusuariosPruebas`
se encuentra en el archivo del postman.

| Usuario                  | Contraseña    | Rol      |
| ------------------------ | ------------- | -------- |
| maxs.admin@casino.com    | Admin@2026    | Admin    |
| juan.operador@casino.com | Operador@2026 | Operador |

---

## Estructura del Excel esperado

El archivo `.xlsx` debe contener las siguientes columnas en la primera fila:

| Columna        | Requerido | Descripción                                     |
| -------------- | --------- | ----------------------------------------------- |
| CodigoProducto | SI        | Código único del producto                       |
| NombreProducto | NO        | Nombre (default: "Sin nombre")                  |
| Descripcion    | NO        | Descripción libre                               |
| Precio         | NO        | Decimal (default: 0)                            |
| Cantidad       | NO        | Entero (default: 0)                             |
| Categoria      | NO        | Categoría (default: "Sin categoría")            |
| Periodo        | NO        | Período ej: 2025-01 (se toma del form si vacío) |

---

## Flujo del sistema

```
1. Usuario hace login → JWT
2. Usuario sube Excel con período → Control Service
3. Control valida → Guarda en BD (Pendiente) → Sube a SeaweedFS → Publica en carga_masiva
4. BulkLoad consume → En proceso → Descarga Excel → Procesa filas → Inserta BD → Finalizado
5. BulkLoad publica en notificaciones
6. Notification consume → Envía email → Notificado
```

---

## Estructura del proyecto

```
atlantic-casino/
├── docker-compose.yml
├── src/
│   ├── ApiGateway/              # YARP Reverse Proxy
│   ├── AuthService/             # JWT Auth + Refresh Tokens
│   │   ├── AuthService.API/
│   │   ├── AuthService.Application/   # CQRS Commands
│   │   ├── AuthService.Domain/
│   │   └── AuthService.Infrastructure/  # Dapper repos
│   ├── ControlService/          # Upload + Publisher
│   ├── BulkLoadService/         # Consumer + Excel processor
│   ├── NotificationService/     # Consumer + MailKit
│   └── Frontend/                # React 18 + Vite
├── infrastructure/
│   ├── sqlserver/
│   │   └── init.sql             # DDL + SP
│   └── docker/
└── docs/
    └── ARCHITECTURE.md
    └── Casino_Atlantic_City.postman_collection.json
```

---

## Variables de entorno clave (.env.example)

```env
# ASP.NET Core
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080

# Mail (configura con tu proveedor SMTP)
Mail__Host=smtp.gmail.com
Mail__Port=587
Mail__User=tu-email@gmail.com
Mail__Password=tu-app-password
Mail__FromName="Casino Atlantic City"

# JWT (cambiar en producción)
Jwt__Secret=CasinoAtlanticCity_SuperSecretKey_2026!@#$$
Jwt__Issuer=casino-auth
Jwt__Audience=casino-api
Jwt__ExpirationMinutes=60

# DB
ConnectionStrings__DefaultConnection="Server=sqlserver;Database=CasinoAtlanticCityDB;User Id=sa;Password=Casino@2026!;TrustServerCertificate=True"
SA_PASSWORD=Casino@2026!

# RabbitMQ
RABBITMQ_DEFAULT_USER=casino
RABBITMQ_DEFAULT_PASS=casino123
RabbitMQ__Host=rabbitmq
RabbitMQ__User=casino
RabbitMQ__Password=casino123

# SeaweedFS
SeaweedFS__FilerUrl=http://seaweedfs-filer:8888

# Upload
Upload__MaxFileSizeMB=50

# AuthService IpRateLimiting
IpRateLimiting__EnableEndpointRateLimiting=true
IpRateLimiting__StackBlockedRequests=false
IpRateLimiting__RealIpHeader=X-Real-IP
IpRateLimiting__ClientIdHeader=X-ClientId
IpRateLimiting__HttpStatusCode=429
IpRateLimiting__QuotaExceededResponse__Content={ "error": "Demasiadas solicitudes. Inténtalo de nuevo más tarde." }
IpRateLimiting__QuotaExceededResponse__ContentType=application/json
IpRateLimiting__GeneralRules__0__Endpoint=*
IpRateLimiting__GeneralRules__0__Period=1m
IpRateLimiting__GeneralRules__0__Limit=100
IpRateLimiting__GeneralRules__1__Endpoint=POST:/api/auth/login
IpRateLimiting__GeneralRules__1__Period=10s
IpRateLimiting__GeneralRules__1__Limit=5

# Cors / API Gateway
Cors__Origins=http://localhost:3000,http://casino-frontend:80
Services__Auth=http://auth-service:8080
Services__Control=http://control-service:8080
```

---

## Postman Collection

Importar `docs/Casino_Atlantic_City.postman_collection.json`

Endpoints disponibles:

- `POST /api/auth/login`
- `POST /api/auth/refresh`
- `POST /api/upload` (multipart/form-data)
- `GET  /api/upload/historial`
- `GET  /api/upload/{id}`
- `GET  /api/upload/{id}/datos`

---

## Parar servicios

```bash
docker-compose down
docker-compose down -v  # eliminar volúmenes también
```

---

## Criterios implementados

| Criterio                         | Estado                            |
| -------------------------------- | --------------------------------- |
| Clean Architecture               | Implementado por servicio         |
| CQRS con MediatR                 | AuthService, ControlService       |
| JWT + Refresh Token              | AuthService                       |
| Rate Limiting                    | Gateway + ControlService          |
| Circuit Breaker (Polly)          | SeaweedFS HTTP client             |
| Retry Pattern (Polly)            | RabbitMQ connections, HTTP        |
| Dapper + Stored Procedures       | Todos los servicios               |
| RabbitMQ (2 colas)               | carga_masiva, notificaciones      |
| SeaweedFS                        | Almacenamiento distribuido        |
| SQL Server + Migraciones         | Script init.sql                   |
| MailKit                          | NotificationService               |
| Docker + docker-compose          | Orquestación completa             |
| Structured Logging (Serilog)     | Todos los servicios               |
| Validación duplicidad período    | BulkLoadService                   |
| Validación duplicidad código     | Stored Procedure                  |
| Auditoría de fallidos            | Tabla AuditoriaFallidos           |
| Frontend React                   | Login, Upload, Historial, Detalle |
| Global Exception Middleware      | Todos los servicios               |
| Estados en tiempo real (polling) | Frontend                          |

---

## Extras

- algunos emojis unicode para los codigos

https://www.w3schools.com/charsets/ref_emoji_symbols.asp

- otro dato importante para ejecutar los comandos de docker-compose sin problemas
  desactiva tu ip version 6 solo para generar las imagenes del docker.

tecla: windows + R -> ncpa.cpl -> clic secundario en tu red wifi
-> desactiva la opcion (Habilitar el protocolo de internet versión 6 (TCP/IPv6))

- Si vas utilizar tu correo Gmail para el envio de notificaciones, tienes que crear una
  contraseña para aplicación ya que desde el año 2022 google tiene la verificación en dos pasos (2FA)

      - desde el navegador que te encuentres logeado a tu cuenta gmail ingresa al siguiente link
      https://myaccount.google.com/apppasswords
      crea tu app con un nombre y al dar Crear.
      - Google te mostrará una contraseña de 16 caracteres en una ventana amarilla.
      Cópiala de inmediato, porque después de cerrar esa ventana no podrás volver a verla
