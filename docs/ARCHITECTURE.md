# Arquitectura del Sistema — Casino Atlantic City

## Microservicios con .NET 9, RabbitMQ, SQL Server, SeaweedFS

---

## 1. Visión General

```
[React Client] → [API Gateway :5000]
                            │
              ┌─────────────┼──────────────┐
              ▼             ▼              ▼
        [Auth :5001] [Control :5002] [BulkLoad :5003]
                         │
                    [RabbitMQ]──────[Notification :5004]
                         │
                   [SeaweedFS]
                         │
                   [SQL Server]
```

---

## 2. Microservicios

| Servicio            | Puerto | Responsabilidad                          |
| ------------------- | ------ | ---------------------------------------- |
| API Gateway         | 5000   | Enrutamiento, validación JWT             |
| AuthService         | 5001   | Login, generación JWT, refresh token     |
| ControlService      | 5002   | Recepción Excel, publicación en cola     |
| BulkLoadService     | 5003   | Consumo cola, procesamiento Excel, DB    |
| NotificationService | 5004   | Consumo cola notificaciones, envío email |
| RabbitMQ            | 5672   | Broker de mensajes                       |
| SeaweedFS           | 9333   | Almacenamiento distribuido de archivos   |
| SQL Server          | 1433   | Persistencia relacional                  |

---

## 3. Colas RabbitMQ

| Cola             | Publicador      | Consumidor          |
| ---------------- | --------------- | ------------------- |
| `carga_masiva`   | ControlService  | BulkLoadService     |
| `notificaciones` | BulkLoadService | NotificationService |

---

## 4. Estados del proceso

```
Pendiente → En proceso → Cargado → Finalizado → Notificado
                │
                └── (error) → Rechazado / Bloqueado
```

---

## 5. Modelo de Base de Datos

```sql
Usuarios          -- Autenticación
CargaArchivo      -- Trazabilidad principal
DetalleCarga      -- Detalle por fila procesada
DataProcesada     -- Registros extraídos del Excel
AuditoriaFallidos -- Registros fallidos / rechazados
```

---

## 6. Patrones Aplicados

- **Clean Architecture** (Domain / Application / Infrastructure / API)
- **CQRS** con MediatR
- **Repository Pattern** con Dapper
- **Circuit Breaker** con Polly
- **Retry Pattern** con Polly
- **Rate Limiting** (ASP.NET Core built-in)
- **Global Exception Handling** Middleware
- **Structured Logging** con Serilog

---

## 7. Estructura de carpetas por microservicio

```
ServiceName/
├── src/
│   ├── ServiceName.API/          # Controllers, Middleware, Program.cs
│   ├── ServiceName.Application/  # Commands, Queries, Handlers (CQRS)
│   ├── ServiceName.Domain/       # Entidades, Interfaces, Enums
│   └── ServiceName.Infrastructure/ # Repositorios, DB, Messaging
├── Dockerfile
└── ServiceName.sln
```
