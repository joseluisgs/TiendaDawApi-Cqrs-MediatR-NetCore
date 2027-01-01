# TiendaDawApi 🛒

![banner](./banner.png)

[![.NET](https://img.shields.io/badge/.NET-11-blue)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-11-blue)](https://dotnet.microsoft.com/en-us/apps/aspnet)
[![C#](https://img.shields.io/badge/C%23-15-blue)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![EF Core](https://img.shields.io/badge/EF%20Core-11-blue)](https://docs.microsoft.com/en-us/ef/core/)
[![OAuth2](https://img.shields.io/badge/OAuth%202.0-Google%20%7C%20GitHub%20%7C%20Microsoft-blue)](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/social/)


**Ejemplo educativo de uso de APIs para el desarrollo de servicios backend en .NET 11 ASP.NET Core y C# 15, implementando arquitectura CQRS con MediatR.**

Una API de comercio electrónico con arquitectura profesional, múltiples bases de datos, patrón CQRS con MediatR, cacheo con Redis, GraphQL, WebSockets para notificaciones en tiempo real y versionado de API.

Este proyecto es una versión avanzada del proyecto origen: [TiendaDawApi-NetCore](https://github.com/joseluisgs/TiendaDawApi-NetCore), donde se ha refactorizado completamente la arquitectura para implementar el patrón CQRS utilizando MediatR como mediator, separando claramente las operaciones de escritura (Commands) de las de lectura (Queries) y utilizando Notifications para eventos asíncronos.

## 🎯 Descripción

TiendaDawApi es una serie de servicios backend desarrollados con .NET 11 ASP.NET Core y C# 15 que implementa una API RESTful completa para una tienda en línea. El proyecto implementa el **patrón CQRS (Command Query Responsibility Segregation)** utilizando **MediatR** como mediator, separando claramente las operaciones de escritura (Commands) de las de lectura (Queries). Además usa GraphQL, WebSockets y SignalR. El proyecto está diseñado con una arquitectura en capas utilizando múltiples bases de datos (PostgreSQL, MongoDB y Redis) para diferentes propósitos educativos para la formación de Desarrollo Web en Entornos Servidor (DAW).

- 🏪 **Gestión de Productos y Categorías**: CRUD completo con validaciones
- 🛒 **Sistema de Pedidos**: Documentos embebidos con MongoDB
- 👥 **Gestión de Usuarios**: Autenticación JWT con roles (ADMIN, USER) + Login externo OAuth 2.0 (Google, GitHub, Microsoft) - modo Custom (BCrypt) o Identity (UserManager) según `Auth:Mode`
- 💾 **Multi-Base de Datos**: PostgreSQL (relacional), MongoDB (documentos), Redis (caché)
- 🔐 **Seguridad**: JWT, OAuth 2.0, validaciones FluentValidation, manejo global de excepciones
- 📡 **APIs Avanzadas**: GraphQL con HotChocolate, WebSockets y SignalR para notificaciones en tiempo real
- ⏰ **Background Jobs**: Tareas programadas con BackgroundService para reportes y sincronización
- 📊 **Versionado de API**: Control de versiones por URL.
- 🧪 **Testing**: Tests con NUnit, Moq, Testcontainers y Newman.
- 🎯 **CQRS + MediatR**: Patrón Command Query Responsibility Segregation con MediatR para desacoplamiento y notificaciones asíncronas

## 📑 Tabla de Contenidos

- [TiendaDawApi 🛒](#tiendadawapi-)
  - [🎯 Descripción](#-descripción)
  - [📑 Tabla de Contenidos](#-tabla-de-contenidos)
  - [✨ Características](#-características)
  - [🚀 Tecnologías](#-tecnologías)
  - [🏃‍♂️ Inicio Rápido](#️-inicio-rápido)
    - [Desarrollo Local](#desarrollo-local)
    - [Desarrollo en Producción con Docker](#desarrollo-en-producción-con-docker)
  - [🧪 Estrategia de Testing](#-estrategia-de-testing)
    - [Ejecución de Tests](#ejecución-de-tests)
      - [Comandos específicos por tipo de test](#comandos-específicos-por-tipo-de-test)
      - [Con coverage](#con-coverage)
      - [Configuración de tests](#configuración-de-tests)
    - [Tests E2E con Newman (Postman), Bruno y Automation](#tests-e2e-con-newman-postman-bruno-y-automation)
      - [Automation (Node)](#automation-node)
      - [Postman (Newman)](#postman-newman)
      - [Bruno (CLI)](#bruno-cli)
  - [📚 Documentación](#-documentación)
    - [Fundamentos y Configuración](#fundamentos-y-configuración)
    - [API y Controllers](#api-y-controllers)
    - [Persistencia de Datos](#persistencia-de-datos)
    - [Lógica de Negocio](#lógica-de-negocio)
    - [Seguridad](#seguridad)
    - [APIs Avanzadas](#apis-avanzadas)
    - [Servicios Externos](#servicios-externos)
    - [Tareas en Segundo Plano](#tareas-en-segundo-plano)
    - [Documentación](#documentación)
    - [Testing y Calidad](#testing-y-calidad)
    - [DevOps y Producción](#devops-y-producción)
    - [Arquitectura](#arquitectura)
  - [⚒️ Diagrama de Clases del Dominio](#️-diagrama-de-clases-del-dominio)
  - [🗄️ Entidades por Base de Datos](#️-entidades-por-base-de-datos)
    - [🐘 PostgreSQL (Escritura: datos maestros)](#-postgresql-escritura-datos-maestros)
    - [🍃 MongoDB (Pedidos - Documentos Embebidos)](#-mongodb-pedidos---documentos-embebidos)
    - [🍃 MongoDB (Read Model CQRS: productos_read)](#-mongodb-read-model-cqrs-productos_read)
  - [📂 Estructura del Proyecto](#-estructura-del-proyecto)
    - [Descripción de Carpetas Principales](#descripción-de-carpetas-principales)
  - [🏗️ Arquitectura Híbrida Onion-Like](#️-arquitectura-híbrida-onion-like)
    - [Principios Fundamentales](#principios-fundamentales)
    - [Capas de la Arquitectura](#capas-de-la-arquitectura)
    - [Estructura de Dependencias](#estructura-de-dependencias)
      - [Ventajas de Esta Arquitectura](#ventajas-de-esta-arquitectura)
    - [🛤️ Railway Oriented Programming (ROP)](#️-railway-oriented-programming-rop)
      - [Conceptos Fundamentales](#conceptos-fundamentales)
      - [Anatomía del Patrón (Two-Track Model)](#anatomía-del-patrón-two-track-model)
      - [Beneficios de ROP](#beneficios-de-rop)
      - [Ejemplos de Uso](#ejemplos-de-uso)
      - [Comparación: ROP vs Try-Catch](#comparación-rop-vs-try-catch)
  - [🎯 Arquitectura CQRS con MediatR](#-arquitectura-cqrs-con-mediatr)
    - [¿Por qué CQRS?](#por-qué-cqrs)
    - [Flujo CQRS con MediatR](#flujo-cqrs-con-mediatr)
    - [Estructura de Funcionalidades](#estructura-de-funcionalidades)
    - [Componentes CQRS](#componentes-cqrs)
    - [Notificaciones (Domain Events)](#notificaciones-domain-events)
    - [Beneficios de MediatR](#beneficios-de-mediatr)
  - [🗄️ Estrategia Multi-Base de Datos](#️-estrategia-multi-base-de-datos)
  - [🔐 Seguridad](#-seguridad)
  - [📡 Endpoints](#-endpoints)
    - [Auth (versionado)](#auth-versionado)
    - [Categorías](#categorías)
    - [Productos](#productos)
    - [Pedidos (Administrador)](#pedidos-administrador)
    - [Pedidos (Usuario - Mis Pedidos)](#pedidos-usuario---mis-pedidos)
    - [Usuarios (Administrador)](#usuarios-administrador)
    - [Usuarios (Perfil Propio)](#usuarios-perfil-propio)
    - [Storage (Archivos)](#storage-archivos)
    - [WebSockets (Tiempo Real)](#websockets-tiempo-real)
    - [SignalR (Realtime)](#signalr-realtime)
    - [GraphQL](#graphql)
  - [👥 Usuarios Demo](#-usuarios-demo)
  - [📝 Licencia](#-licencia)
  - [👨‍💻 Autor](#-autor)
    - [Contacto](#contacto)
  - [Licencia de uso](#licencia-de-uso)


## ✨ Características

- 🏪 **CRUD Completo**: Productos, Categorías, Pedidos y Usuarios
- 🧩 **CQRS con MediatR**: Commands/Queries/Notifications por funcionalidad (escritura y lectura desacopladas)
- 🔄 **Read model CQRS**: PostgreSQL → MongoDB (`productos_read`) sincronizado por eventos de dominio
- 🔐 **Autenticación JWT**: Token-based con roles y claims + Login externo OAuth 2.0
- 🔐 **Auth:Mode switchable**: Custom (BCrypt) o Identity (UserManager) vía configuración
- 🔒 **HTTPS + HSTS**: Redirección HTTP→HTTPS, HSTS 365 días, Security Headers
- 📧 **Notificaciones por Email**: Envío asíncrono con MailKit (pipeline Polly: retry + circuit breaker)
- 📊 **Cacheo con Redis**: Patrón Cache-Aside para mejorar rendimiento
- ⚡ **Caché HTTP**: `OutputCache` 60s con invalidación por tags + revalidación `ETag`/`304`
- 📡 **GraphQL**: Consultas flexibles con HotChocolate
- 🔌 **WebSockets/SignalR**: Notificaciones en tiempo real personalizadas por roles
- ⏰ **Background Jobs**: Tareas programadas con BackgroundService (reportes semanales de productos)
- 📈 **Serie histórica y feed (Cassandra)**: histórico de precios por producto y feed de actividad por usuario con **TTL nativo de 180 días**
- 🗄️ **Multi-Database**: PostgreSQL + MongoDB + Cassandra + Redis
- 📈 **Versionado de API**: Control de versiones por URL
- ✅ **Validaciones**: FluentValidation declarativo
- 🛡️ **Exception Handling**: Middleware global de errores
- 🏥 **Health Checks**: `GET /health` con sondeo de PostgreSQL y MongoDB (200 OK / 503)
- 📄 **Paginación real en BD**: `Skip/Take` (EF) y `Skip/Limit` (Mongo) con metadatos
- 🔁 **Result → HTTP**: extensión central `ToHttpResult()` para los errores de dominio
- 🗃️ **Backup/Restore**: export e import de productos, categorías y proveedores en **zip, json o csv**, con `dryRun`, upsert por clave e informe de errores de fila que no abortan la operación (solo ADMIN, subida limitada a 10 MB)
- 📊 **Estadísticas al vuelo**: 9 endpoints admin (resumen, serie temporal, rankings, embudo de estados, inventario y precios) calculados en cada petición sobre los datos existentes — sin tablas de agregados ni jobs
- 🏷️ **Proveedor por producto**: entidad con relación 1:N, **ID estilo YouTube** de 11 caracteres generado en la aplicación y desnormalizado en el DTO de producto (junto a la categoría)
- 🧪 **Pruebas de backup y estadísticas**: codecs CSV/ZIP con round-trip, protección anti zip-bomb y tests de la secuencia de identidad tras un restore
- 🐳 **Docker**: Contenedores para desarrollo y producción
- 🧪 **Testing**: Unit (NUnit + Moq), integración (Testcontainers) y E2E (Newman / Bruno / Automation)

## 🚀 Tecnologías

- **.NET 11 con C# 15** - Plataforma principal
- **ASP.NET Core Web API** - Framework REST
- **ASP.NET Core Identity** - Autenticación y autorización alternativa (Auth:Mode=Identity) + OAuth 2.0 externo
- **EF Core 11** - ORM con PostgreSQL y MongoDB
- **PostgreSQL 17** - Base de datos relacional
- **MongoDB 7.0** - Base de datos de documentos
- **Cassandra 5.0 (CassandraCSharpDriver)** - Base de datos de columnas para series temporales (histórico de precios y feed con TTL nativo)
- **Redis** - Cache distribuido
- **JWT** - Autenticación basada en tokens
- **OAuth 2.0 (Google/GitHub/Microsoft)** - Login externo opcional
- **MediatR** - Mediator pattern para CQRS Commands, Queries y Notifications
- **FluentValidation** - Validaciones declarativas
- **AutoMapper** - Mapeo de objetos
- **Websockets/SignalR** - WebSockets en tiempo real puros y usando SignalR
- **HotChocolate** - GraphQL server
- **NUnit + Moq** - Testing unitario de Handlers
- **Polly 8** - Resiliencia (Retry, CircuitBreaker, Timeout) en el envío de emails
- **ROP nativo (union types)** - Railway Oriented Programming sin librerías externas: `Result<T, E>` (C# 15) + `DomainError closed`
- **Testcontainers** - Tests de integración con bases de datos reales
- **Bruno CLI** - Pruebas E2E de API
- **Newman / Bruno / Node** - Ejecuciones E2E (colecciones + Automation runner)
- **Swashbuckle/Swagger** - Documentación automática de API
- **Coverlet** - Métricas de coverage
- **Docker** - Containerización
- **BackgroundService** - Tareas programadas y jobs en segundo plano
- **Security Headers** - X-Content-Type-Options, X-Frame-Options, Content-Security-Policy, Referrer-Policy
- **System.IO.Compression (BCL)** - ZIP del backup sin dependencias externas, con límite de entradas y de tamaño descomprimido (anti zip-bomb)
- **CSV RFC4180 propio** - Codificador/decodificador sin paquetes NuGet: comillas, comas dentro de campo, UTF-8 con BOM para Excel y cultura invariante
- **Generador de IDs estilo YouTube** - `ValueGenerator` de EF Core + atributo `IdYouTube` de validación (Base64url de 11 caracteres, no correlativo)
- **SQL con `OVERRIDING SYSTEM VALUE`** - Altas con ID explícito en el restore y re-sincronización de la secuencia de identidad

## 🏃‍♂️ Inicio Rápido

### Desarrollo Local

```bash
# Clonar repositorio
git clone https://github.com/joseluisgs/TiendaDawApi-Cqrs-MediatR-NetCore.git
cd TiendaDawApi-Cqrs-MediatR-NetCore

# Restaurar dependencias
dotnet restore

# Iniciar servicios (PostgreSQL y MongoDB, la cache con Redis es opcional, usa en memoria si no está)
docker compose -f docker-compose.local.yml up -d

# Ejecutar aplicación en modo desarrollo
dotnet run --project TiendaApi.Api

# O con Hot Reload
dotnet watch run --project TiendaApi.Api

# Acceso a la API (Desarrollo - HTTP)
start http://localhost:5031

# Acceso a Swagger UI (Desarrollo - HTTP)
start http://localhost:5031/swagger

# Health check (200 OK / 503 si alguna dependencia cae)
start http://localhost:5031/health

# Login externo OAuth 2.0 (requiere configurar ClientId/Secret)
# GET http://localhost:5031/api/v1/auth/external/Google
# GET http://localhost:5031/api/v1/auth/external/GitHub
# GET http://localhost:5031/api/v1/auth/external/Microsoft

> **Nota:** En producción, la API usa HTTPS obligatorio con HSTS.

> **OAuth 2.0:** Para activar los logins externos, configura los ClientId/Secret con
> `dotnet user-secrets` y activa los proveedores en `appsettings.Development.json`
> (`Auth:{Provider}:Enabled = true`). Ver [doc/17](doc/17-jwt-authentication.md).
```

### Desarrollo en Producción con Docker

Para desplegar en producción, usa `docker-compose.prod.yml` que incluye todos los servicios con configuración optimizada:

```bash
# Crear archivo .env con tus variables de producción
cp .env.prod.example .env
# Edita .env con tus contraseñas y configuración segura

# Construir y ejecutar todos los servicios
docker compose -f docker-compose.prod.yml up -d --build

# Ver logs de la API
docker compose -f docker-compose.prod.yml logs -f api

# Ver logs de todos los servicios
docker compose -f docker-compose.prod.yml logs -f

# Detener servicios
docker compose -f docker-compose.prod.yml down

# Detener y eliminar volúmenes
docker compose -f docker-compose.prod.yml down -v
```

**Servicios incluidos:**
- **PostgreSQL** (puerto 5432): Base de datos relacional
- **MongoDB** (puerto 27017): Base de datos de documentos
- **Redis** (puerto 6379): Cache distribuido
- **API** (puerto 5000): Tu aplicación containerizada

**Variables de entorno requeridas en `.env`:**
```env
POSTGRES_USER=admin
POSTGRES_PASSWORD=tu_contraseña_segura
POSTGRES_DB=tienda
MONGO_ROOT_USER=admin
MONGO_ROOT_PASSWORD=tu_contraseña_segura
MONGO_DB=tienda
JWT_KEY=TuClaveJWTMuyLargaYSegura123456789
JWT_ISSUER=TiendaApi
JWT_AUDIENCE=TiendaApi
SMTP_USERNAME=tu@email.com
SMTP_PASSWORD=tu_contraseña_app
API_PORT=5000
```



## 🧪 Estrategia de Testing

TiendaDawApi implementa una pirámide de pruebas profesional:

- **Unit Tests**: Validación de CQRS Handlers, Repositories y Controllers — NUnit + Moq
- **Integration Tests**: Bases de datos reales con Testcontainers (PostgreSQL + MongoDB)
- **E2E**: Colecciones **Newman** (Postman) y **Bruno** + runner **Automation** en Node contra la API en `:5031`
- **Coverage**: Indicadores de cobertura con Coverlet

### Ejecución de Tests

```bash
# 🚀 Ejecutar TODOS los tests (requiere Docker ejecutándose)
dotnet test
```

#### Comandos específicos por tipo de test

| Escenario                                     | Comando                                                 | Docker |
| --------------------------------------------- | ------------------------------------------------------- | ------ |
| **Solo unitarios** (rápido, sin dependencias) | `dotnet test --filter "FullyQualifiedName~Unit"`        | ❌      |
| **Solo integración** (requiere servicios)     | `dotnet test --filter "FullyQualifiedName~Integration"` | ✅      |
| **Todos** (completo: unit + integración)      | `dotnet test`                                           | ✅      |

#### Con coverage

```bash
# Ejecutar todos los tests con coverage
dotnet test --collect:"XPlat Code Coverage"

# Ver reporte de coverage
open coverage/index.html
```

#### Configuración de tests

- **Integration Tests**: No paralelos (`[NonParallelizable]`) para evitar conflictos de recursos
- **CI** (`.github/workflows/ci.yml`): 
  - Job `test`: Unit tests siempre (filtro `~Unit` + coverage)
  - Job `test-integration`: Solo bajo demanda con `workflow_dispatch` en main
  - Job `validate-docs`: Genera la documentación con DocFX

### Tests E2E con Newman (Postman), Bruno y Automation

Pruebas end-to-end de la API. **Requisito:** la API levantada en `http://localhost:5031`
(rate limit `100/15s` general y `10/min` auth → los comandos llevan `--delay 250` / `--delay-request 250`).

**Estado de BD:** en desarrollo la API **recrea las tres bases de datos al arrancar**
(PostgreSQL, MongoDB y Cassandra) con sus datos de semilla — no hace falta ningún paso
manual antes de la suite. Si repites la suite varias veces seguidas, **reinicia la API
entre corridas** para volver al estado semilla (los datos se acumulan mientras la API
siga viva). Para un reset total de contenedores queda `./Reset-Database.ps1`.

#### Automation (Node)

```bash
# Chequea todos los controladores; sin instalar nada (Node 18+)
# Si no hay API levantada, el runner la levanta y la para él solo
node TiendaApi.Tests.E2E/Automation/test-runner.mjs

# Modo externo: solo la suite, contra una API ya corriendo
BASE_URL=http://localhost:5031 node TiendaApi.Tests.E2E/Automation/test-runner.mjs
```

Sale con código `0` si todo OK, `1` si algo falla (listo para CI).

#### Postman (Newman)

```bash
# Opción 1: Con Docker (recomendado; informes en reports/)
cd TiendaApi.Tests.E2E/Postman-Cli
docker compose up --build
start reports/report.html

# Opción 2: Con Newman local (API ya levantada en :5031)
# OJO: ejecutar desde el directorio de la colección: newman resuelve los
# ficheros adjuntos (test-image.png, backup-ejemplo.json) relativos al CWD
npm install -g newman
cd TiendaApi.Tests.E2E/Postman-Cli
newman run TiendaApi.NetCore.postman_collection.json \
  -e TiendaApi.NetCore.postman_environment.json \
  --delay-request 250 \
  -r cli,html,json,junit --reporter-html-export report.html \
  --reporter-json-export report.json \
  --reporter-junit-export junit-report.xml
```

**La colección completa** en una sola ejecución. Si el rate limit corta la ejecución (429), ejecútala por
carpetas con `--folder` (así se validó en desarrollo: 4 tandas, exit 0).

**Colección disponible en:** `TiendaApi.Tests.E2E/Postman-Cli/`

**Informes generados** (carpeta `reports/`, ignorada por git):
- `report.html` - Informe visual
- `report.json` - Datos estructurados
- `junit-report.xml` - Para CI/CD

#### Bruno (CLI)

```bash
# Opción 1: Con Docker (imagen oficial usebruno/cli; informes en reports/)
cd TiendaApi.Tests.E2E/Bruno-Cli
docker compose up --build
start reports/report.html

# Opción 2: Con Bruno CLI local — ejecución única (los tokens NO sobreviven entre tandas)
npm install -g @usebruno/cli
cd TiendaApi.Tests.E2E/Bruno-Local
bru run "0 - SETUP" "1 - AUTHENTICATION" "2 - CATEGORÍAS" "3 - PRODUCTOS" \
  "4 - PEDIDOS (Usuario)" "5 - PEDIDOS (Admin)" \
  "6 - USUARIOS/Gestión Admin" "6 - USUARIOS/Perfil Propio" "7 - STORAGE" \
  "10 - GRAPHQL CATEGORÍAS" "11 - GRAPHQL PRODUCTOS" "17 - GRAPHQL PEDIDOS" \
  "90 - TEARDOWN" \
  --env-file "environments/TiendaApi__NET_-_Environment.json" --delay 250
# Ejecución completa sin fallos (la raíz "6 - USUARIOS" no recursa en bru: hay
# que pasar las subcarpetas, igual que el docker-compose). Fuera de esta
# ejecución: "12 - WEBSOCKETS" (la CLI no soporta WS → ENOTFOUND preexistente)
```

**Tests disponibles en:** `TiendaApi.Tests.E2E/{Bruno-Cli, Bruno-Local}/`

**Informes generados:**
- `report.html` - Informe visual
- `report.json` - Datos estructurados
- `junit-report.xml` - Para CI/CD

## 📚 Documentación

Para una comprensión profunda de la arquitectura y las tecnologías utilizadas, consulta los documentos en la carpeta [`doc/`](doc/):

### Fundamentos y Configuración
| #   | Documento                                                          | Descripción                    |
| --- | ------------------------------------------------------------------ | ------------------------------ |
| 01  | [Configuración proyectos .NET](doc/01-configuracion-proyectos-dotnet.md)  | IDEs, estructura, herramientas |
| 02  | [Arquitectura Pipeline HTTP](doc/02-arquitectura-pipeline-http.md) | Middlewares, Request/Response  |
| 03  | [Inyección Dependencias](doc/03-inyeccion-dependencias.md)         | DI Containers, Scopes          |

### API y Controllers
| #   | Documento                                             | Descripción                     |
| --- | ----------------------------------------------------- | ------------------------------- |
| 04  | [Controladores REST](doc/04-controladores-rest.md)    | Routing, Model Binding, Actions |
| 05  | [Validación en Cascada](doc/05-validacion-cascada.md) | Data Annotations, validaciones  |
| 06  | [REST Best Practices](doc/06-rest-best-practices.md)  | Convenciones REST               |

### Persistencia de Datos
| #   | Documento                                          | Descripción          |
| --- | -------------------------------------------------- | -------------------- |
| 07  | [Repository Pattern](doc/07-repository-pattern.md) | Abstracción de datos |
| 08  | [EF Core PostgreSQL](doc/08-ef-core-postgresql.md) | ORM relacional       |
| 09  | [MongoDB y Cassandra](doc/09-mongodb-cassandra.md)    | Base de documentos   |
| 10  | [Redis Caching](doc/10-redis-caching.md)           | Cache-Aside pattern  |

### Lógica de Negocio
| #   | Documento                                                  | Descripción                       |
| --- | ---------------------------------------------------------- | --------------------------------- |
| 11  | [Patrón Result](doc/11-patron-result.md)                   | Railway Oriented Programming      |
| 12  | [CQRS Commands Queries](doc/12-cqrs-commands-queries.md)   | Commands, Queries, Notifications  |
| 13  | [Servicios Negocio](doc/13-servicios-negocio.md)           | Servicios de aplicación           |
| 14  | [MediatR Eventos](doc/14-mediatr-cqrs-eventos.md)         | Pipeline Behaviors, Eventos      |
| 15  | [Pedidos y Transacciones](doc/15-pedidos-transacciones.md) | Transacciones, CQRS en pedidos   |
| 16  | [Mapeadores](doc/16-mapeadores.md)                         | AutoMapper vs extensiones         |
| 33  | [Estadísticas](doc/33-estadisticas.md)                     | Cálculo al vuelo de los datos     |
| 34  | [Backup y Restore](doc/34-backup-restore.md)               | Export/Import zip, json y csv     |

### Seguridad
| #   | Documento                                          | Descripción              |
| --- | -------------------------------------------------- | ------------------------ |
| 17  | [JWT Authentication](doc/17-jwt-authentication.md) | Manual e Identity + OAuth 2.0 |
| 18  | [Autorización Roles](doc/18-autorizacion-roles.md) | Policies, Roles          |
| 19  | [Seguridad HTTP](doc/19-seguridad-http.md)         | HSTS, HTTPS, Headers     |

### APIs Avanzadas
| #   | Documento                          | Descripción  |
| --- | ---------------------------------- | ------------ |
| 20  | [WebSockets](doc/20-websockets.md) | Tiempo real  |
| 21  | [GraphQL](doc/21-graphql.md)       | HotChocolate |

### Servicios Externos
| #   | Documento                                  | Descripción          |
| --- | ------------------------------------------ | -------------------- |
| 22  | [File Storage](doc/22-file-storage.md)     | Almacenamiento local |
| 23  | [Email Services](doc/23-email-services.md) | MailKit              |

### Tareas en Segundo Plano
| #   | Documento                                    | Descripción        |
| --- | -------------------------------------------- | ------------------ |
| 24  | [Background Jobs](doc/24-background-jobs.md) | Tareas programadas |

### Documentación
| #   | Documento                                        | Descripción         |
| --- | ------------------------------------------------ | ------------------- |
| 25  | [Documentación API](doc/25-documentacion-api.md) | Swagger, Versionado |

### Testing y Calidad
| #   | Documento                    | Descripción            |
| --- | ---------------------------- | ---------------------- |
| 26  | [Testing](doc/26-testing.md) | Unit, Integración, E2E |

### DevOps y Producción
| #   | Documento                                    | Descripción              |
| --- | -------------------------------------------- | ------------------------ |
| 27  | [Docker](doc/27-docker-ci-cd.md)             | Contenedores, pipelines  |
| 28  | [Logging](doc/28-logging.md)                 | Serilog, trazabilidad    |
| 29  | [Optimización](doc/29-optimizacion.md)       | Rendimiento              |
| 30  | [CI/CD con GitHub Actions](doc/30-ci-cd.md) | Pipelines, automatización |

### Arquitectura
| #   | Documento                                                 | Descripción                       |
| --- | --------------------------------------------------------- | --------------------------------- |
| 31  | [Clean Architecture](doc/31-clean-architecture.md)        | Capas, estructura                 |
| 32  | [Organización Program.cs](doc/32-organizacion-program.md) | Extension Methods, modularización |

## ⚒️ Diagrama de Clases del Dominio

```mermaid
classDiagram
  direction TB

  %% ENUMS
  class UserRole {
    <<enumeration>>
    +ADMIN = "ADMIN"
    +USER = "USER"
  }

  class PedidoEstado {
    <<enumeration>>
    +PENDIENTE = "PENDIENTE"
    +PROCESANDO = "PROCESANDO"
    +ENVIADO = "ENVIADO"
    +ENTREGADO = "ENTREGADO"
    +CANCELADO = "CANCELADO"
  }

  %% CLASES PRINCIPALES - PostgreSQL
  class User {
    +long Id
    +string Username
    +string Email
    +string PasswordHash
    +string? Avatar
    +string Role
    +bool IsDeleted
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +IsLocalAvatar()
    +HasDefaultAvatar()
    +GetAvatarUrl()
  }

  class UserLogin {
    +long Id
    +long UserId
    +string LoginProvider
    +string ProviderKey
    +string? ProviderDisplayName
    +DateTime CreatedAt
  }

  class Categoria {
    +long Id
    +string Nombre
    +bool IsDeleted
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +ICollection~Producto~ Productos
  }

  class Proveedor {
    +string Codigo
    +string Nombre
    +string? Descripcion
    +string? Contacto
    +bool IsDeleted
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +ICollection~Producto~ Productos
  }

  class Producto {
    +long Id
    +string Nombre
    +string Descripcion
    +decimal Precio
    +int Stock
    +string? Imagen
    +long CategoriaId
    +string? ProveedorId
    +bool IsDeleted
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +byte[] RowVersion
    +Categoria Categoria
    +Proveedor? Proveedor
    +IsLocalImage()
    +HasDefaultImage()
    +GetImagenUrl()
  }

  %% CLASES EMBEBIDAS - MongoDB
  class Pedido {
    +ObjectId Id
    +long UserId
    +Destinatario Destinatario
    +List~PedidoItem~ Items
    +decimal Total
    +PedidoEstado Estado
    +string DireccionEnvio
    +bool IsDeleted
    +DateTime CreatedAt
    +DateTime UpdatedAt
  }

  class PedidoItem {
    +long ProductoId
    +string NombreProducto
    +int Cantidad
    +decimal Precio
    +decimal Subtotal
  }

  class Destinatario {
    +string NombreCompleto
    +string Email
    +string Telefono
    +Direccion Direccion
  }

  class Direccion {
    +string Calle
    +string Numero
    +string Ciudad
    +string Provincia
    +string Pais
    +string CodigoPostal
  }

  %% READ MODEL - MongoDB (queries CQRS: replica de PostgreSQL)
  class ProductoRead {
    +long Id
    +string Nombre
    +string Descripcion
    +decimal Precio
    +int Stock
    +string? Imagen
    +bool IsDeleted
    +long CategoriaId
    +CategoriaRead Categoria
    +DateTime CreatedAt
    +DateTime UpdatedAt
    +DateTime SyncAt
  }

  class CategoriaRead {
    +long Id
    +string Nombre
  }

  %% RELACIONES - Enums y Composiciones
  User ..> UserRole : "usa rol"
  ProductoRead *-- CategoriaRead : "categoria embebida"
  ProductoRead ..> Producto : "replica (mismo Id)"
  Pedido ..> PedidoEstado : "usa estado"
  User "1" --> "*" Pedido : "referencia"
User "1" --> "*" UserLogin : "vincula"
  Categoria "1" --> "*" Producto : "tiene"
  Producto "*" --> "1" Categoria : "pertenece"
  Proveedor "1" --> "*" Producto : "tiene"
  Producto "*" --> "1" Proveedor : "suministra"
  Pedido "1" *-- "1" Destinatario : "compone"
  Pedido "1" *-- "*" PedidoItem : "compone items"
  Destinatario "1" *-- "1" Direccion : "compone"
  PedidoItem "*" --> "1" Producto : "referencia"
```

## 🗄️ Entidades por Base de Datos

Distribución CQRS de los datos:

- ✍️ **Escrituras (Commands)** → **PostgreSQL** (fuente de verdad)
- 📖 **Queries de Productos** → **MongoDB `productos_read`** (read model desnormalizado, sincronizado por eventos)
- 📖 **Queries de Usuarios y Categorías** → **PostgreSQL** (sin read model propio)
- 🛒 **Pedidos** → **MongoDB** (documentos embebidos, escritura y lectura)
- ⚡ **Caché de lectura** → **Redis** (Cache-Aside) o memoria en desarrollo

### 🐘 PostgreSQL (Escritura: datos maestros)
```mermaid
erDiagram
    CATEGORIA ||--o{ PRODUCTO : "tiene"
    PROVEEDOR ||--o{ PRODUCTO : "tiene"
    
    USER {
        bigint Id PK
        string Username
        string Email
        string PasswordHash
        string Avatar
        string Role
        bool IsDeleted
    }
    
    USER_LOGIN {
        bigint Id PK
        bigint UserId FK
        string LoginProvider
        string ProviderKey
        string ProviderDisplayName
    }
    
    USER ||--o{ USER_LOGIN : "vincula"
    
    CATEGORIA {
        bigint Id PK
        string Nombre
        bool IsDeleted
    }
    
    PRODUCTO {
        bigint Id PK
        string Nombre
        string Descripcion
        decimal Precio
        int Stock
        bigint CategoriaId FK
        string ProveedorId FK
        bool IsDeleted
    }

    PROVEEDOR {
        string Codigo PK
        string Nombre
        string Descripcion
        string Contacto
        bool IsDeleted
    }
```

### 🍃 MongoDB (Pedidos - Documentos Embebidos)
```mermaid
erDiagram
    USER ||--o{ PEDIDO : "referencia"
    PEDIDO }o--o{ PEDIDO_ITEM : "items"
    PEDIDO }o--|| DESTINATARIO : "destinatario"
    DESTINATARIO }o--|| DIRECCION : "direccion"
    PEDIDO_ITEM }o--|| PRODUCTO : "referencia"
    
    PEDIDO {
        objectId Id PK
        long UserId FK
        object Destinatario
        array Items
        decimal Total
        string Estado
    }
    
    PEDIDO_ITEM {
        long ProductoId FK
        string NombreProducto
        int Cantidad
        decimal Precio
        decimal Subtotal
    }
    
    DESTINATARIO {
        string NombreCompleto
        string Email
        string Telefono
        object Direccion
    }
    
    DIRECCION {
        string Calle
        string Ciudad
        string Provincia
        string Pais
        string CodigoPostal
    }
```

### 🍃 MongoDB (Read Model CQRS: productos_read)

Réplica desnormalizada de los productos desde PostgreSQL para responder las queries
(sincronizada con Domain Events + seeder de arranque; `SyncAt` marca la última réplica):

```mermaid
erDiagram
    PRODUCTO_READ ||--o| CATEGORIA_READ : "categoria embebida"

    PRODUCTO_READ {
        long Id PK "mismo Id que PostgreSQL"
        string Nombre
        string Descripcion
        decimal Precio
        int Stock
        string Imagen
        bool IsDeleted
        long CategoriaId FK
        datetime CreatedAt
        datetime UpdatedAt
        datetime SyncAt "momento de la replica"
    }

    CATEGORIA_READ {
        long Id PK "FK a PostgreSQL"
        string Nombre
    }
```

**Resumen:**
| Base de Datos    | Rol en CQRS                                  | Entidades                                   | Tipo                 |
| ---------------- | -------------------------------------------- | ------------------------------------------- | -------------------- |
| **🐘 PostgreSQL** | Escrituras y queries de usuarios/categorías  | User, Categoria, Producto, Proveedor                   | Relacional (FK)      |
| **🍃 MongoDB**    | Read model de productos + pedidos            | productos_read; Pedido, PedidoItem, Destinatario, Direccion | Documentos embebidos |
| **🗄️ Cassandra** | Escritura y lectura (series temporales) | Serie de precios por producto, feed de usuario | CassandraCSharpDriver (partición + clustering + TTL) |
| **🔴 Redis**      | Caché de lectura (Cache-Aside)               | Claves por entidad/usuario                  | Key-value            |



## 📂 Estructura del Proyecto

```
TiendaDawApi-Cqrs-MediatR-NetCore/
├── TiendaApi.slnx                    # Solución global de .NET (formato moderno)
├── docker-compose.local.yml          # Desarrollo local (PostgreSQL, MongoDB, Adminer, Mongo Express)
├── docker-compose.prod.yml           # Producción (API + PostgreSQL + MongoDB + Redis containerizados)
├── .env.example                      # Variables de entorno de ejemplo
├── .env.development                  # Variables para desarrollo local
├── .env.prod.example                 # Alternativa para docker-compose.prod.yml
├── FASES-MEJORAS.md                  # Plan de fases de mejora (0-12) con verificaciones
├── BITACORA.md                       # Bitácora por fase (commits + checklist de replicación)
├── CONTRATO-PARIDAD.md               # Contrato de paridad API origen ↔ CQRS
├── Reset-Database.ps1                # Reset de BD local (down -v + up + seeds)
│
├── TiendaApi.Api/                    # Proyecto Principal (ASP.NET Core 11)
│   ├── Program.cs                    # Configuración de Pipeline, DI y MediatR
│   ├── Controllers/                  # Controladores REST que usan IMediator
│   ├── MediatR/                     # CQRS Handlers con MediatR
│   │   ├── Auth/                     # Commands de autenticación
│   │   ├── Categorias/               # Commands, Queries y Notifications de categorías
│   │   ├── Productos/                # Commands, Queries, Notifications y Sync del read model
│   │   ├── Pedidos/                  # Commands, Queries y Notifications de pedidos
│   │   └── Users/                    # Commands, Queries y Notifications de usuarios
│   ├── Services/                     # Servicios de infraestructura
│   │   ├── Auth/                     # Token JWT y autenticación
│   │   ├── Background/               # Background Jobs y tareas programadas
│   │   ├── Cache/                    # Servicio de cache (Redis / memoria)
│   │   ├── Email/                    # Servicio de email (MailKit + pipeline Polly)
│   │   ├── Productos/                # Fachada de lectura de productos (caché + MongoDB)
│   │   └── Storage/                  # Servicios de almacenamiento de archivos
│   ├── Repositories/                 # Acceso a datos (Categorias, Proveedor, Productos, Pedidos, Usuarios, Auth)
│   ├── Models/                       # Modelos de dominio (User, UserLogin, Producto, Categoria, Pedido) + Models/Read
│   ├── Dtos/                         # Data Transfer Objects (Request/Response, Auth)
│   ├── Data/                         # DbContext, Seeders y configuración (Abstractions, Interceptors, Seed)
│   ├── Migrations/                   # Migraciones EF Core (InitialCreate, AddOptimizationIndexes)
│   ├── Mappers/                      # Mapeadores (Modelos <-> DTO <-> Read)
│   ├── Validators/                   # Validadores FluentValidation
│   ├── Middleware/                   # Manejo global de excepciones
│   ├── Extensions/                   # Extensiones de dominio (DomainErrorExtensions, ToHttpResult)
│   ├── GraphQL/                      # Schema y tipos HotChocolate (usa MediatR)
│   ├── Realtime/                     # WebSockets nativo y SignalR Hubs
│   ├── Helpers/                      # Utilidades y extensiones
│   ├── Errors/                       # Errores personalizados de dominio (Result pattern)
│   ├── Exceptions/                   # Excepciones personalizadas
│   ├── Infrastructures/              # Extension Methods (DI, OutputCache, Polly, HealthChecks, SignalR, etc.)
│   ├── Properties/                   # Configuración de lanzamiento (puertos 5031/7161)
│   ├── wwwroot/                      # Archivos estáticos (uploads, imágenes)
│   ├── appsettings.json              # Configuración general
│   ├── appsettings.Development.json  # Desarrollo (conexiones locales)
│   ├── appsettings.Production.json   # Producción (variables sensibles)
│   └── Dockerfile                    # Multi-stage build para producción
│
├── TiendaApi.Tests/                  # Pruebas Unitarias y de Integración
│   ├── Unit/                         # Tests unitarios (Features, Controllers, Services, Infrastructures)
│   ├── Integration/                  # Tests de integración con Testcontainers (PostgreSQL + MongoDB)
│   └── coverage/                     # Reporte de cobertura de código
│
├── TiendaApi.Tests.E2E/              # Tests E2E (Postman + Bruno + Automation)
│   ├── Automation/                   # Runner Node sin dependencias (test-runner.mjs)
│   ├── Postman-Cli/                  # Colección Postman + compose Newman
│   │   ├── TiendaApi.NetCore.postman_collection.json
│   │   ├── TiendaApi.NetCore.postman_environment.json
│   │   ├── test-image.png
│   │   ├── docker-compose.yml
│   │   └── reports/                  # Informes generados (gitignored)
│   ├── Bruno-Local/                  # Colección Bruno para ejecución local (CLI)
│   │   ├── 0 - SETUP/ a 90 - TEARDOWN/  # 12 carpetas de peticiones
│   │   ├── environments/TiendaApi__NET_-_Environment.json
│   │   ├── assets/test-image.png
│   │   └── results.json              # Último informe (gitignored)
│   └── Bruno-Cli/                    # Misma colección optimizada para Docker (usebruno/cli)
│       ├── docker-compose.yml
│       ├── environments/local.bru
│       └── reports/                  # Informes generados (gitignored)
│
├── TiendaApi.Clients/                # Clientes frontend de ejemplo
│   └── ClientBlazor/                 # Cliente Blazor (ClientBlazor.Cliente, .E2E, .Tests)
│
├── doc/                              # Documentación técnica (34 guías)
└── README.md                         # Este archivo
```

### Descripción de Carpetas Principales

| Carpeta               | Propósito                  | Contenido                                                                                     |
| --------------------- | -------------------------- | --------------------------------------------------------------------------------------------- |
| **Controllers**       | Entry points HTTP          | AuthController, CategoriasController, ProveedoresController, ProductosController, PedidosController, UsersController, StorageController |
| **Features**          | CQRS Handlers (MediatR)    | Commands (escritura), Queries (lectura), Notifications (eventos) y Sync del read model por dominio |
| **Services**          | Infraestructura y fachadas | AuthService, CacheService (Redis/memoria), MailKitEmailService (con Polly), ProductoService (lectura Mongo), StorageService |
| **Repositories**      | Abstracción de datos       | CategoriaRepository, ProveedorRepository, ProductoRepository, UserRepository, PedidosRepository (EF/Native), ProductoReadRepository (MongoDB) |
| **Models**            | Modelos de dominio         | User, Producto, Categoria, Pedido, Direccion, Destinatario + Models/Read (read model)         |
| **Dtos**              | Transferencia de datos     | Request/Response para API                                                                     |
| **Mappers**           | Modelos <-> DTO            | AutoMapper y funciones de extensión (incl. ToRead)                                            |
| **Validators**        | Validación de entrada      | FluentValidation rules                                                                        |
| **Extensions**        | Patrón Result → HTTP       | `DomainErrorExtensions.ToHttpResult()` para los errores de dominio                            |
| **Middleware**        | Manejo de errores          | GlobalExceptionHandler                                                                        |
| **GraphQL**           | Queries, Mutations, Subs   | Schema HotChocolate                                                                           |
| **Realtime**          | Tiempo real (WS + SignalR) | WebSocket Handlers y SignalR Hubs para notificaciones por usuario/rol                         |
| **Infrastructures**   | Configuración modular      | Extension Methods para DI, OutputCache, Polly, HealthChecks, SignalR, WebSockets              |
| **TiendaApi.Clients** | Clientes frontend          | ClientBlazor (ClientBlazor.Cliente, .E2E, .Tests)                                             |

## 🏗️ Arquitectura Híbrida Onion-Like

El proyecto implementa una **arquitectura híbrida inspirada en Onion Architecture**, combinando los mejores principios de arquitectura limpia con las ventajas de ASP.NET Core. Esta hibridación sitúa los **modelos de dominio en el centro** (core), permitiendo un diseño desacoplado, testeable y mantenible.

### Principios Fundamentales

| Principio                           | Implementación                                                        |
| ----------------------------------- | --------------------------------------------------------------------- |
| **Core en el centro**               | Modelos (User, Producto, Categoria, Pedido) sin dependencias externas |
| **Inversión de dependencias**       | Interfaces en core, implementaciones en infraestructura               |
| **Separación de responsabilidades** | Controllers → Services → Repositories → Data                          |
| **Cross-cutting concerns**          | AutoMapper, FluentValidation, Result Pattern como utilidades          |
| **Multi-Database**                  | PostgreSQL (escritura), MongoDB (lectura CQRS y pedidos), Redis (caché) |

### Capas de la Arquitectura

```mermaid
graph TB
    subgraph "🌍 External Layer - Entry Points"
        REST[REST API<br/>HTTP Controllers]
        GQL[GraphQL<br/>HotChocolate]
        WS[WebSocket<br/>SignalR]
        SMTP[SMTP<br/>MailKit]
        FS[File System<br/>wwwroot/uploads]
        BG[Background Jobs<br/>BackgroundService<br/>Reportes]
    end

    subgraph "🎯 Application Layer - API"
        subgraph "Controllers & Filters"
            CTRL[Controllers<br/>Auth, Categorias,<br/>Proveedores, Productos, Pedidos, Users]
            FILT[Filters<br/>Auth, Validation,<br/>Exception]
        end
        subgraph "Middleware Pipeline"
            MID[Middleware<br/>Pipeline]
            AUTH[JWT Auth<br/>Bearer Token]
            EXC[Exception<br/>Handler]
            CORS[CORS]
            LOG[Logging]
        end
    end

    subgraph "🔷 Core Layer - Domain & Application"
        subgraph "CQRS Handlers (MediatR)"
            CMD[Commands<br/>Create, Update, Delete]
            QRY[Queries<br/>Get, GetAll, GetBy]
            NOT[Notifications<br/>Events, Signals]
        end
        subgraph "Cross-Cutting Concerns"
            ROP[Result~T,E&gt;<br/>Railway Oriented<br/>Programming]
            VAL[FluentValidation<br/>Declarative Rules]
            MAP[AutoMapper<br/>Entity ↔ DTO]
            ERR[Domain Errors<br/>Custom Errors]
        end
        subgraph "Domain Entities"
            DOM[Entities<br/>User, Producto,<br/>Categoria, Pedido]
            DTO[DTOs<br/>Request/Response]
            ENU[Enums<br/>UserRole, PedidoEstado]
        end
    end

    subgraph "🔴 Infrastructure Layer - Data & External"
        subgraph "Data Access"
            REPO[Repositories<br/>Abstraction Layer]
            EF[EF Core<br/>PostgreSQL Provider]
            MONGO[MongoDB<br/>Driver]
            REDIS[Redis<br/>Cache Client]
        end
        subgraph "Security"
            JWT[JWT Tokens<br/>Generation & Validation]
            BCRYPT[BCrypt<br/>Password Hashing]
            CLAIMS[Claims & Roles<br/>Authorization]
        end
        subgraph "External Services"
            SVC[Services<br/>Email, Storage,<br/>Background]
            SMTP_EXT[SMTP Service<br/>MailKit]
            FS_EXT[File Storage<br/>Static Files]
        end
    end

    subgraph "💾 Data Stores"
        PG[("🐘 PostgreSQL<br/>ESCRITURA (commands)<br/>Users, Categorias, Productos, Proveedores")]
        MONGO_DB[("🍃 MongoDB<br/>LECTURA (queries CQRS)<br/>productos_read + Pedidos")]
        REDIS_DB[(🔴 Redis<br/>Caché de lectura<br/>Cache-Aside)]
    end

    %% Flujo de datos
    REST --> CTRL
    GQL --> CTRL
    WS --> CTRL
    
    CTRL --> FILT
    FILT --> MID
    MID --> AUTH
    MID --> EXC
    MID --> CORS
    MID --> LOG
    
    CTRL --> CMD
    CTRL --> QRY
    CMD --> ROP
    CMD --> VAL
    CMD --> MAP
    
    CMD --> DTO
    CMD --> DOM
    
    DTO --> MAP
    MAP --> DOM
    
    CMD --> REPO
    QRY --> REPO
    REPO --> EF
    REPO --> MONGO
    REPO --> REDIS
    
    EF --> PG
    MONGO --> MONGO_DB
    REDIS --> REDIS_DB

    %% CQRS: lectura → read model + caché; notifications → sync y evict
    QRY --> MONGO
    QRY --> REDIS
    CMD --> NOT
    NOT --> MONGO
    NOT --> REDIS
    
    CTRL --> JWT
    CTRL --> BCRYPT
    CTRL --> CLAIMS
    
    SVC --> SMTP_EXT
    SVC --> FS_EXT

    %% Estilos
    style REST fill:#3498db,color:#fff
    style GQL fill:#e74c3c,color:#fff
    style WS fill:#9b59b6,color:#fff
    style BG fill:#8e44ad,color:#fff
    style CTRL fill:#2980b9,color:#fff
    style SVC fill:#16a085,color:#fff
    style DOM fill:#f39c12,color:#000
    style REPO fill:#16a085,color:#fff
    style PG fill:#3366cc,color:#fff
    style MONGO_DB fill:#47a248,color:#fff
    style REDIS_DB fill:#dc382d,color:#fff
    style ROP fill:#e91e63,color:#fff
    style VAL fill:#00bcd4,color:#fff
    style MAP fill:#ff9800,color:#000
    style CMD fill:#2ecc71,color:#fff
    style QRY fill:#3498db,color:#fff
    style NOT fill:#9b59b6,color:#fff
```

### Estructura de Dependencias

```mermaid
graph TB
    subgraph "🟣 External Layer" 
        REST["🌐 REST API<br/>HTTP"]
        GQL["📡 GraphQL<br/>HotChocolate"]
        WS["🔌 WebSocket<br/>SignalR"]
        SMTP["📧 SMTP<br/>MailKit"]
        FS["📁 File System<br/>wwwroot/uploads"]
        BG["⏰ Background Jobs<br/>BackgroundService"]
    end

    subgraph "🔵 Application Layer"
        CTRL["🎯 Controllers<br/>Auth, Categorias, Productos<br/>Proveedores, Pedidos, Users, GraphQL"]
        FILT["🔍 Filters & Middleware<br/>Auth, Validation, Exception<br/>JWT, CORS, RateLimit"]
    end

    subgraph "🟠 Core Layer"
        CQRS["🎯 CQRS Handlers<br/>MediatR Commands<br/>Queries, Notifications"]
        CCC["🛠️ Cross-Cutting<br/>AutoMapper, FluentValidation<br/>Result~T,E&gt;, Errors"]
    end

    subgraph "🟡 Abstractions"
        REPO["💾 Repositories<br/>IUser, IProducto, ICategoria<br/>IPedidos, IBackgroundTask"]
    end

    subgraph "🔴 Infrastructure"
        DA["💾 Data Access<br/>Repositories, EF Core<br/>MongoDB, Redis"]
        SVC["🏢 Services<br/>Auth, Cache, Email<br/>Storage, Background"]
        DS["🗄️ Data Stores<br/>PostgreSQL (escritura)<br/>MongoDB productos_read (lectura)<br/>Redis (caché)"]
        SEC["🔐 Security<br/>JWT, BCrypt, Claims<br/>Roles, Policies"]
        EXT["📧 External Services<br/>SMTP, File System<br/>SignalR, Background Jobs"]
    end

    REST & GQL & WS & SMTP & FS & BG === CTRL
    CTRL === FILT
    FILT === CQRS
    CQRS === CCC
    CCC === REPO
    CQRS ==> SVC
    SVC ==> DA
    REPO ==> DA
    DA ==> DS & SEC & EXT
```

#### Ventajas de Esta Arquitectura

| Ventaja            | Descripción                                |
| ------------------ | ------------------------------------------ |
| **Testabilidad**   | Core sin dependencias → fácil mocking      |
| **Mantenibilidad** | Cambios en infraestructura no afectan core |
| **Flexibilidad**   | Multi-database strategy implementado       |
| **Escalabilidad**  | Separación clara de responsabilidades      |
| **Seguridad**      | JWT, BCrypt, Claims bien encapsulados      |

### 🛤️ Railway Oriented Programming (ROP)

El proyecto implementa **Railway Oriented Programming (ROP)** con **union types nativos de C# 15** — `Result<T, E>` vive en el propio proyecto (`TiendaApi.Api.Results`), sin librerías externas: un valor `T` **o** un error `E`, nunca ambos. Se crean por **conversión implícita** (`return valor;` / `return error;`) y se consumen con `switch` exhaustivo, manejando errores sin necesidad de exceptions ni try-catch.

#### Conceptos Fundamentales

| Concepto       | Descripción                                    | Ejemplo                                                  |
| -------------- | ---------------------------------------------- | -------------------------------------------------------- |
| **Result**     | Union type que encapsula éxito o fallo         | `Result<T, E>` (C# 15)                                  |
| **Valor**      | Camino happy path: se devuelve el valor        | `return value;` (conversión implícita)                   |
| **Error**      | Camino de error: se devuelve el error tipado   | `return error;` (conversión implícita)                   |
| **Guarda**     | Corta el flujo si el resultado es error        | `if (r is DomainError e) return e;`                      |
| **Extracción** | Obtiene el valor cuando lo hay                 | `if (r is not Tipo v) { /* usar v */ }`                  |
| **Switch**     | Maneja ambos casos (éxito y fallo), exhaustivo | `r switch { Tipo v => …, DomainError e => … }`           |
| **Validación** | Corta con error si no se cumple la condición   | `if (!ok) return ProductoError.X();`                     |

#### Anatomía del Patrón (Two-Track Model)

Dos vías que nunca se cruzan: la del **éxito** avanza con guardas hasta el `switch` final; la del **error** se corta en cuanto aparece y se propaga hasta el controlador, que lo mapea a HTTP con `ToHttpResult<T>()`.

```text
                          ┌─ guardas OK ─→ valor ─→ switch ─→ HTTP 200/201
entrada ──→ Result<T, E> ─┤
                          └─ error ──────→ corta ──→ switch ─→ HTTP 4xx/5xx
```

#### Beneficios de ROP

| Beneficio          | Descripción                                  |
| ------------------ | -------------------------------------------- |
| **Sin Exceptions** | Los errores son valores, no excepciones      |
| **Composabilidad** | Encadenar operaciones de forma segura        |
| **Tipado Seguro**  | El tipo de error está en la firma del método |
| **Legibilidad**    | Flujo lineal en lugar de if-else anidados    |
| **Testeabilidad**  | Facilidad para testear casos de error        |

#### Ejemplos de Uso
**Flujo secuencial con guardas:**
```csharp
public async Task<Result<PedidoDto, DomainError>> CreatePedidoAsync(PedidoRequestDto dto)
{
    var validacion = await ValidateAsync(dto);
    if (validacion is DomainError error) return error;      // corta si falla

    var stock = await ValidateStockAsync(dto);
    if (stock is DomainError stockError) return stockError; // corta si falla

    var creado = await CreatePedidoAsync(dto);
    if (creado is not Pedido p) return creado;              // error → se propaga tal cual

    return _mapper.Map<PedidoDto>(p);                      // transforma el valor
}
```

**Errores de dominio (hojas `closed` de `DomainError`):**
```csharp
// Cada dominio tiene sus fábricas sobre hojas sealed:
// NotFoundError (404), ValidationError (400), ConflictError (409),
// BusinessRuleError (422), UnauthorizedError (401), ForbiddenError (403),
// InternalError (500).

// Uso en el servicio — conversión implícita, sin fábricas de Result:
if (producto is null)
    return ProductoError.NotFound(id);

return producto;
```

**Patrón en Controllers:**
```csharp
[HttpPost]
public async Task<ActionResult<ProductoDto>> Create([FromBody] ProductoRequestDto dto)
{
    var result = await _productoService.CreateAsync(dto);

    return result switch
    {
        ProductoDto producto => CreatedAtAction(nameof(GetById), new { id = producto.Id }, producto),
        DomainError error => error.ToHttpResult<ProductoDto>()
    };
}
```

#### Comparación: ROP vs Try-Catch

| Aspecto         | Try-Catch tradicional     | ROP                     |
| --------------- | ------------------------- | ----------------------- |
| **Errores**     | Exceptions                | Valores                 |
| **Flujo**       | Saltos inesperados        | Lineal                  |
| **Tipado**      | Exception genérica        | Error tipado específico |
| **Composición** | Difícil                   | natural con guardas y switch |
| **Performance** | Costoso (stack unwinding) | Barato (union type) |

#### Tests del patrón (recetas)

El union no tiene miembros: las aserciones se escriben con **pattern matching** (lo que se comprueba es idéntico al patrón con librería):

```csharp
// Éxito (solo flag)
(result is DomainError).Should().BeFalse("se esperaba éxito");

// Éxito + valor: extracción con switch (brazo de valor primero)
var productos = result switch
{
    IEnumerable<ProductoDto> v => v,
    DomainError e => throw new InvalidOperationException($"Se esperaba éxito, llegó: {e.Message}")
};
productos.Should().HaveCount(1);

// Error: guarda que vincula el error
if (result is not DomainError error) throw new InvalidOperationException("Se esperaba un error");
error.Should().BeOfType<NotFoundError>();
```

## 🎯 Arquitectura CQRS con MediatR

El proyecto implementa el patrón **CQRS (Command Query Responsibility Segregation)** utilizando **MediatR** como mediator, separando claramente las operaciones de escritura (Commands) de las de lectura (Queries).

### ¿Por qué CQRS?

| Aspecto                  | Sin CQRS                         | Con CQRS                              |
| ------------------------ | -------------------------------- | ------------------------------------- |
| **Lectura/Escritura**    | Mismo modelo para ambos          | Modelos independientes                |
| **Flexibilidad**        | Una forma de consultas          | Múltiples estrategias de lectura     |
| **Rendimiento**         | Optimizado para escritura       | Lecturas optimizadas específicamente |
| **Mantenimiento**       | Lógica mezclada                 | Responsabilidades claramente separadas|

### Flujo CQRS con MediatR

```mermaid
sequenceDiagram
    participant Client as Cliente (HTTP/GraphQL)
    participant Controller as Controller
    participant MediatR as MediatR
    participant Handler as Handler
    participant PG as 🐘 PostgreSQL<br/>BD de escritura
    participant Mongo as 🍃 MongoDB<br/>productos_read (lectura)
    participant Cache as 🔴 Caché<br/>Memory / Redis

    rect rgba(59, 130, 246, 0.10)
    Note over Client, Cache: COMMAND (Escritura) — fuente de verdad: PostgreSQL
    Client->>Controller: POST /productos (CreateProductoCommand)
    Controller->>MediatR: Send(command)
    MediatR->>Handler: CreateProductoCommandHandler
    Handler->>PG: INSERT (EF Core)
    PG-->>Handler: producto creado
    Handler->>Cache: EvictByTagAsync (invalida tags producto/categoría)
    Handler-->>MediatR: Publish(ProductoCreadoNotification)
    Note over MediatR, Mongo: Notification → SyncHandler: réplica PG → read model
    MediatR->>Mongo: upsert en productos_read
    MediatR-->>Handler: publish completado
    Handler-->>MediatR: Result<ProductoDto>
    MediatR-->>Controller: Result<ProductoDto>
    Controller-->>Client: 201 Created
    end

    rect rgba(34, 197, 94, 0.10)
    Note over Client, Cache: QUERY (Lectura) — productos desde MongoDB
    Client->>Controller: GET /productos/{id} (GetProductoByIdQuery)
    Controller->>MediatR: Send(query)
    MediatR->>Handler: GetProductoByIdQueryHandler
    alt caché hit
        Handler->>Cache: get clave
        Cache-->>Handler: ProductoDto en caché
    else caché miss
        Handler->>Mongo: find productos_read (desnormalizado)
        Mongo-->>Handler: documento
        Handler->>Cache: set con TTL
    end
    Handler-->>Controller: ProductoDto
    Controller-->>Client: 200 OK
    end

    Note over Controller, PG: Queries de USUARIOS y CATEGORÍAS leen PostgreSQL (sin read model)
```

### Estructura de Funcionalidades

```
MediatR/
├── Auth/
│   └── Commands/
│       └── LoginCommand.cs
│       └── RegisterCommand.cs
├── Categorias/
│   ├── Commands/
│   │   ├── CreateCategoriaCommand.cs
│   │   ├── UpdateCategoriaCommand.cs
│   │   └── DeleteCategoriaCommand.cs
│   ├── Queries/
│   │   ├── GetAllCategoriasQuery.cs
│   │   └── GetCategoriaByIdQuery.cs
│   └── Notifications/
│       └── CategoriaEliminadaNotification.cs
├── Productos/
│   ├── Commands/
│   ├── Queries/
│   └── Notifications/
│       ├── ProductoCreadoNotification.cs
│       └── ProductoEliminadoNotification.cs
├── Pedidos/
│   ├── Commands/
│   ├── Queries/
│   └── Notifications/
│       ├── PedidoCreadoNotification.cs
│       └── EstadoPedidoActualizadoNotification.cs
└── Users/
    ├── Commands/
    ├── Queries/
    └── Notifications/
        └── UsuarioRegistradoNotification.cs
```

### Componentes CQRS

| Componente          | Propósito                                    | Ejemplo                                |
| ------------------- | -------------------------------------------- | -------------------------------------- |
| **Command**         | Solicitud de cambio de estado                | `CreateProductoCommand`               |
| **Query**          | Solicitud de datos (sin efectos secundarios) | `GetProductoByIdQuery`                |
| **Notification**   | Evento que se publica sin respuesta esperada| `ProductoCreadoNotification`          |
| **IRequest**       | Interfaz base para Commands/Queries         | `IRequest<TResponse>`                 |
| **IRequestHandler**| Interfaz para procesar Requests            | `IRequestHandler<TRequest, TResponse>`|
| **INotificationHandler** | Interfaz para procesar Notifications | `INotificationHandler<TNotification>` |

### Notificaciones (Domain Events)

Las **Notifications** en MediatR son equivalentes a los **Domain Events** en DDD. Se usan para:

1. **Notificaciones en tiempo real**: SignalR/WebSocket cuando ocurre un cambio
2. **Envío de emails**: Notificaciones asíncronas al usuario
3. **Auditoría**: Registro de acciones del sistema
4. **Integraciones**: Sincronización con sistemas externos

```csharp
// Publicar notificación (en un Handler): UN Publish dispara TODOS los canales
await _mediator.Publish(new PedidoCreadoNotification(pedido), cancellationToken);

// Manejar notificación (múltiples handlers, uno por canal)
public class PedidoCreadoSignalRHandler : INotificationHandler<PedidoCreadoNotification>
{
    public async Task Handle(PedidoCreadoNotification notification, CancellationToken ct)
    {
        // Dueño (grupo user-{id}) + administradores (grupo admins):
        // nunca Clients.All, para que nadie vea pedidos ajenos.
        await _hubContext.SendPedidoToUserAndAdminsAsync(
            notification.Pedido.UserId, "PedidoCreado", payload, ct);
    }
}

public class PedidoCreadoWebSocketHandler : INotificationHandler<PedidoCreadoNotification>
{
    public async Task Handle(PedidoCreadoNotification notification, CancellationToken ct)
    {
        await _webSocketHandler.NotifyUserAndAdminsAsync(notification.Pedido.UserId, notificacion);
    }
}

public class PedidoCreadoEmailHandler : INotificationHandler<PedidoCreadoNotification>
{
    public async Task Handle(PedidoCreadoNotification notification, CancellationToken ct)
    {
        await _emailService.EnqueueEmailAsync(mensaje, ct);
    }
}
```

### Beneficios de MediatR

- **Desacoplamiento**: Controllers no conocen la implementación de los handlers
- **Single Responsibility**: Cada handler hace una sola cosa
- **Testabilidad**: Handlers fáciles de unit testear con mocking
- **Behaviors (pipeline)**: Reservados por MediatR; hoy la validación y la caché se resuelven en los handlers (ver `doc/14`)
- **Mediator Pattern**: Comunicación indirecta entre componentes

> **Documentación detallada**: Ver [doc/12-cqrs-commands-queries.md](./doc/12-cqrs-commands-queries.md) y [doc/14-mediatr-cqrs-eventos.md](./doc/14-mediatr-cqrs-eventos.md)

## 🗄️ Estrategia Multi-Base de Datos


| Base de Datos    | Uso                                  | Entidades                                   | Tecnologías                                         |
| ---------------- | ------------------------------------ | ------------------------------------------- | --------------------------------------------------- |
| **🐘 PostgreSQL** | Escritura (commands) y queries de usuarios/categorías | User, Categoria, Producto, Proveedor                   | EF Core SQL (System.ComponentModel.DataAnnotations) |
| **🍃 MongoDB**    | Read model de queries de productos + pedidos transaccionales | productos_read; Pedido, PedidoItem, Destinatario, Direccion | MongoDB.Driver nativo (por defecto) + EF Core MongoDB (opcional) |
| **🔴 Redis**      | Caché distribuida de lectura               | Sessions, consultas frecuentes              | StackExchange.Redis (Cache-Aside)                   |


**Patrón de datos:**
- PostgreSQL: Entidades normalizadas con Foreign Keys (fuente de verdad)
- MongoDB: Documentos embebidos para mantener historial de precios (los items del pedido no cambian si el producto cambia)
- Cassandra: una tabla por consulta (Q-A serie, Q-B feed) sin joins; el dual-write desde la aplicación mantiene las copias al día + read model `productos_read` (réplica CQRS de los productos para las queries)

## 🔐 Seguridad

- ✅ **JWT Authentication**: Tokens Bearer con expiración configurable
- ✅ **Auth:Mode Dual**: Custom (BCrypt manual) o Identity (UserManager/PBKDF2) según `Auth:Mode` en configuración
- ✅ **OAuth 2.0 Externo**: Login con Google, GitHub y Microsoft (configurable por entorno)
- ✅ **Role-Based Authorization**: ADMIN y USER roles con políticas granulares
- ✅ **FluentValidation**: Validaciones declarativas en DTOs
- ✅ **Global Exception Handler**: Respuestas de error consistentes y centralizadas
- ✅ **Password Hashing**: BCrypt con salt aleatorio y work factor configurable
- ✅ **Soft Delete**: Eliminación lógica en entidades (IsDeleted)
- ✅ **JWT Claims**: Información de usuario (sub, email, role, jti) en tokens
- ✅ **CORS Policy**: Configuración de orígenes permitidos
- ✅ **WebSocket Security**: WS nativo con autenticación via query string (`?token=JWT`)
- ✅ **SignalR Security**: Hubs con `[Authorize]`, Context.User disponible, grupos dinámicos (user-{id}, admins)
- ✅ **Concurrency Control**: RowVersion para control de concurrencia optimista
- ✅ **EF Core Parameterization**: Protección contra SQL Injection via LINQ
- ✅ **HTTPS + HSTS**: Redirección HTTP→HTTPS y HSTS con max-age 365 días
- ✅ **Security Headers**: X-Content-Type-Options, X-Frame-Options, Content-Security-Policy, Referrer-Policy, Permissions-Policy

> **Ver más:** [Seguridad HTTP](doc/19-seguridad-http.md) · [JWT Authentication](doc/17-jwt-authentication.md) · [Autorización por Roles](doc/18-autorizacion-roles.md)

### 🔐 Auth:Mode - Custom vs Identity

La autenticación se configura con `Auth:Mode` en `appsettings.json`. **ASP.NET Core Identity** es el sistema de autenticación de Microsoft (UserManager/SignInManager, tablas `AspNet*`, PBKDF2): este proyecto lo ofrece como modo alternativo al enfoque manual.

La API soporta **4 modos de funcionamiento**, y todos producen el mismo JWT Bearer:

| # | Modo | Cómo valida la contraseña | Login externo | Implementación |
|---|------|---------------------------|---------------|----------------|
| 1 | **JWT manual** (`Auth:Mode=Custom`) | `BCrypt.Verify()` (hash `$2a$11$...`) | - | `AuthService` |
| 2 | **JWT con Identity** (`Auth:Mode=Identity`) | `SignInManager.CheckPasswordSignInAsync()` (PBKDF2, `AQAAAA...`) | - | `IdentityAuthService` |
| 3 | **OAuth manual** (Google/GitHub/Microsoft) | - (el proveedor autentica) | Tabla propia `user_logins` + dummy hash | `OAuthConfig` + `AuthService.LoginExternalAsync` |
| 4 | **OAuth con Identity** | - (el proveedor autentica) | `AspNetUserLogins` + `UserManager.AddLoginAsync()` | `OAuthConfig` + `IdentityAuthService.LoginExternalAsync` |

Los modos 1/2 se eligen con `Auth:Mode`; los 3/4 con `Auth:{Proveedor}:Enabled` (y el callback usa el servicio del modo activo). El middleware JWT `[Authorize]` es idéntico en los 4.

| Modo | Descripción | Hash | Servicio |
| ---- | ----------- | ---- | -------- |
| `Custom` (default) | Enfoque propio: BCrypt manual + JWT Bearer | BCrypt (`$2a$11$...`) | `AuthService` |
| `Identity` | ASP.NET Core Identity (UserManager/SignInManager) + JWT Bearer | PBKDF2 (`AQAAAAEAACcQ...`) | `IdentityAuthService` |

```json
{
  "Auth": {
    "Mode": "Custom",   // "Custom" o "Identity"
    "Google": { "Enabled": false },
    "GitHub": { "Enabled": false },
    "Microsoft": { "Enabled": false }
  }
}
```

🎓 **En clase**: ambos modos comparten el mismo contrato (`IAuthService`) y producen el mismo JWT. La diferencia es **cómo** se valida la contraseña internamente. Cambiar de modo:

1. Cambiar `Auth:Mode` en `appsettings.json`
2. Aplicar las migraciones pendientes (en desarrollo se aplican solas al arrancar; la migración `AddIdentity` crea las tablas `AspNet*` y renombra `Username`→`UserName`)
3. Reiniciar - el seed crea los usuarios con el algoritmo correcto según el modo

> **Contraseñas seed (unificadas)**: en AMBOS modos (`Custom` e `Identity`) los usuarios seed son `admin` / `Admin123!` y `userdaw` / `Userdaw123!`. El modo solo cambia el algoritmo del hash (BCrypt vs PBKDF2), nunca las credenciales — definen `SeedCredentials.cs`, que consumen el seeder, el mensaje de arranque y los tests.

> **Nota**: cambiar de modo **no invalida usuarios existentes**, pero los hashes no son intercambiables (un usuario creado en Custom no puede hacer login en Identity y viceversa, salvo que se re-hasheen las contraseñas).

> **Diferencia con el modo de validación**: este proyecto registra `AddFluentValidationAutoValidation()` en el pipeline MVC, así que un DTO inválido (username corto, email mal formado) se rechaza con **400 en ambos modos** antes de llegar al servicio. Las fallas de *política de Identity* (p.ej. una contraseña que incumple los requisitos de UserManager) solo pueden aparecer en modo Identity y se mapean a **422** (`BusinessRuleError`).

## 📡 Endpoints

### Auth (versionado)

| Endpoint                              | Método | Auth | Descripción                                        |
| ------------------------------------- | ------ | ---- | -------------------------------------------------- |
| `/api/v1/auth/signup`                | POST   | No   | Registrar nuevo usuario                            |
| `/api/v1/auth/signin`                | POST   | No   | Iniciar sesión y obtener JWT                       |
| `/api/v1/auth/external/{provider}`   | GET    | No   | Login externo: redirige a Google/GitHub/Microsoft  |
| `/api/v1/auth/external-callback`     | GET    | No   | Callback del proveedor → devuelve JWT propio       |

> 🚪 **Login Externo OAuth 2.0**: los proveedores se activan con `Auth:{Provider}:Enabled` en appsettings. Los ClientId/Secret van en user-secrets o variables de entorno, nunca en appsettings.json.

### Categorías

| Endpoint               | Método | Auth  | Descripción                       |
| ---------------------- | ------ | ----- | --------------------------------- |
| `/api/v1/categorias`      | GET    | No    | Obtener todas (paginado, filtros) |
| `/api/v1/categorias/{id}` | GET    | No    | Obtener por ID                    |
| `/api/v1/categorias`      | POST   | ADMIN | Crear categoría                   |
| `/api/v1/categorias/{id}` | PUT    | ADMIN | Actualizar categoría              |
| `/api/v1/categorias/{id}` | DELETE | ADMIN | Eliminar categoría                |

### Proveedores

| Endpoint                    | Método | Auth  | Descripción                                          |
| --------------------------- | ------ | ----- | ---------------------------------------------------- |
| `/api/v1/proveedores`          | GET    | ADMIN | Obtener todos (paginado, filtros)                    |
| `/api/v1/proveedores/{codigo}` | GET    | ADMIN | Obtener por código (11 caracteres estilo YouTube)    |
| `/api/v1/proveedores`          | POST   | ADMIN | Crear proveedor (si no se envía código, lo genera)   |
| `/api/v1/proveedores/{codigo}` | PUT    | ADMIN | Actualizar proveedor (el código es la clave)         |
| `/api/v1/proveedores/{codigo}` | DELETE | ADMIN | Eliminar proveedor (422 si tiene productos asociados) |

### Estadísticas

> Cálculo al vuelo sobre los datos existentes: sin tablas de agregados ni trabajos
> de fondo. Todas son de solo lectura y **solo ADMIN**, porque incluyen cifras de
> negocio y datos de clientes.

| Endpoint                                   | Método | Auth  | Descripción                                                        |
| ------------------------------------------ | ------ | ----- | ------------------------------------------------------------------ |
| `/api/v1/estadisticas/resumen`                | GET    | ADMIN | Resumen general: ventas, estados, inventario y comparativa          |
| `/api/v1/estadisticas/ventas`                 | GET    | ADMIN | Serie temporal (`agrupar=dia\|semana\|mes`) con huecos a cero        |
| `/api/v1/estadisticas/productos-mas-vendidos` | GET    | ADMIN | Ranking por `orden=unidades\|recaudacion` (top 1-50)                 |
| `/api/v1/estadisticas/categorias`             | GET    | ADMIN | Rendimiento por categoría (incluye las que no venden)               |
| `/api/v1/estadisticas/proveedores`            | GET    | ADMIN | Rendimiento por proveedor                                           |
| `/api/v1/estadisticas/estados`                | GET    | ADMIN | Embudo de estados; los cancelados se reportan aparte                |
| `/api/v1/estadisticas/clientes`               | GET    | ADMIN | Clientes con más gasto y su producto favorito                       |
| `/api/v1/estadisticas/inventario`             | GET    | ADMIN | Valor del stock, agotados y productos con `stockMax` o menos        |
| `/api/v1/estadisticas/precios`                | GET    | ADMIN | Histórico de precios (mínimo, máximo, media y variación)            |

### Backup

> Exporta e importa datos completos en **zip, json o csv**. Es solo ADMIN y la
> subida está limitada a 10 MB. El import hace **upsert por clave** (id en
> categorías y productos, código en proveedores), admite `dryRun=true` para
> validar sin escribir y devuelve un informe con los errores de fila — que no
> abortan la operación.

| Endpoint                  | Método | Auth  | Descripción                                                        |
| ------------------------- | ------ | ----- | ------------------------------------------------------------------ |
| `/api/v1/backup/export`      | GET    | ADMIN | Descarga (`formato=zip\|json\|csv`, `entidades=...`, `incluirBorrados`) |
| `/api/v1/backup/import`      | POST   | ADMIN | Subida multipart con `dryRun` y `formato`; informe de la importación |
| `/api/v1/backup/formatos`    | GET    | ADMIN | Catálogo: formatos, entidades, límites y reglas                     |

### Productos

| Endpoint                                 | Método | Auth  | Descripción                       |
| ---------------------------------------- | ------ | ----- | --------------------------------- |
| `/api/v1/productos`                         | GET    | No    | Obtener todos (paginado, filtros) |
| `/api/v1/productos/{id}`                    | GET    | No    | Obtener por ID                    |
| `/api/v1/productos/categoria/{categoriaId}` | GET    | No    | Productos por categoría           |
| `/api/v1/productos`                         | POST   | ADMIN | Crear producto                    |
| `/api/v1/productos/{id}`                    | PUT    | ADMIN | Actualizar producto               |
| `/api/v1/productos/{id}`                    | DELETE | ADMIN | Eliminar producto                 |
| `/api/v1/productos/{id}/imagen`             | PATCH  | ADMIN | Actualizar imagen                 |
| `/api/v1/productos/{id}`                    | PATCH  | ADMIN | Actualizar parcialmente           |

### Pedidos (Administrador)

| Endpoint                   | Método | Auth  | Descripción              |
| -------------------------- | ------ | ----- | ------------------------ |
| `/api/v1/pedidos`             | GET    | ADMIN | Obtener todos            |
| `/api/v1/pedidos/paged`       | GET    | ADMIN | Obtener todos (paginado) |
| `/api/v1/pedidos/{id}`        | GET    | ADMIN | Obtener por ID           |
| `/api/v1/pedidos`             | PUT    | ADMIN | Actualizar pedido        |
| `/api/v1/pedidos/{id}`        | DELETE | ADMIN | Eliminar pedido          |
| `/api/v1/pedidos/{id}/estado` | PUT    | ADMIN | Actualizar estado        |

### Pedidos (Usuario - Mis Pedidos)

| Endpoint                | Método | Auth | Descripción                  |
| ----------------------- | ------ | ---- | ---------------------------- |
| `/api/v1/pedidos/me`       | GET    | USER | Mis pedidos                  |
| `/api/v1/pedidos/me/paged` | GET    | USER | Mis pedidos (paginado)       |
| `/api/v1/pedidos/me/{id}`  | GET    | USER | Obtener pedido propio por ID |
| `/api/v1/pedidos/me`       | POST   | USER | Crear nuevo pedido           |
| `/api/v1/pedidos/me/{id}`  | PUT    | USER | Actualizar pedido propio     |
| `/api/v1/pedidos/me/{id}`  | DELETE | USER | Cancelar pedido propio       |

### Usuarios (Administrador)

| Endpoint                 | Método | Auth  | Descripción                       |
| ------------------------ | ------ | ----- | --------------------------------- |
| `/api/v1/users`             | GET    | ADMIN | Obtener todos (paginado, filtros) |
| `/api/v1/users/{id}`        | GET    | ADMIN | Obtener por ID                    |
| `/api/v1/users`             | POST   | ADMIN | Crear usuario                     |
| `/api/v1/users/{id}`        | PUT    | ADMIN | Actualizar usuario                |
| `/api/v1/users/{id}`        | DELETE | ADMIN | Eliminar usuario                  |
| `/api/v1/users/{id}/avatar` | PATCH  | USER* | Actualizar avatar                 |

### Usuarios (Perfil Propio)

| Endpoint                | Método | Auth | Descripción          |
| ----------------------- | ------ | ---- | -------------------- |
| `/api/v1/users/me/profile` | GET    | USER | Obtener mi perfil    |
| `/api/v1/users/me/profile` | PUT    | USER | Actualizar mi perfil |
| `/api/v1/users/me/profile` | DELETE | USER | Eliminar mi cuenta   |

### Storage (Archivos)

| Endpoint            | Método | Auth | Descripción                |
| ------------------- | ------ | ---- | -------------------------- |
| `/storage/{**path}` | GET    | No   | Obtener archivo (imágenes) |

### WebSockets (Tiempo Real)

| Endpoint                         | Auth | Descripción                             | Eventos                                              |
| -------------------------------- | ---- | --------------------------------------- | ---------------------------------------------------- |
| `ws://host/ws/productos`         | No   | Notificaciones de productos (broadcast) | PRODUCTO_CREADO, PRODUCTO_ACTUALIZADO, PRODUCTO_ELIMINADO |
| `ws://host/ws/pedidos?token=JWT` | JWT  | Notificaciones de pedidos (por rol)     | PEDIDO_CREADO, PEDIDO_ESTADO_ACTUALIZADO, PEDIDO_ELIMINADO |

**WebSocket Productos:** Broadcast a todos los clientes conectados (sin autenticación).

**WebSocket Pedidos:**
- USER: Solo recibe notificaciones de SUS pedidos
- ADMIN: Recibe notificaciones de TODOS los pedidos
- Requiere JWT token como query string: `?token=JWT_TOKEN`

### SignalR (Realtime)

| Endpoint          | Auth | Descripción                             | Eventos                                                |
| ----------------- | ---- | --------------------------------------- | ------------------------------------------------------ |
| `/hubs/productos` | No   | Notificaciones de productos (broadcast) | ProductoCreado, ProductoActualizado, ProductoEliminado |
| `/hubs/pedidos`   | JWT  | Notificaciones de pedidos (por rol)     | PedidoCreado, PedidoActualizado, PedidoEliminado       |

**SignalR Productos:** Broadcast a todos los clientes conectados (sin autenticación).

**SignalR Pedidos:**
- USER: Solo recibe notificaciones de SUS pedidos (grupo `user-{id}`)
- ADMIN: Recibe notificaciones de TODOS los pedidos (grupo `admins`)
- Requiere JWT token via `accessTokenFactory()` en cliente

**Cliente JavaScript:**
```javascript
const connection = new HubConnectionBuilder()
    .withUrl("/hubs/pedidos", {
        accessTokenFactory: () => jwtToken
    })
    .build();

connection.on("PedidoCreado", (pedido) => {
    console.log("Nuevo pedido:", pedido);
});

await connection.start();
```

### GraphQL

| Endpoint   | Método | Descripción                                       |
| ---------- | ------ | ------------------------------------------------- |
| `/graphql` | POST   | Endpoint GraphQL (ejecución de queries/mutations) |
| `/graphql` | GET    | Playground (GraphiQL) servido por HotChocolate    |

**Queries disponibles:**

```graphql
# Productos
productos                    # Todos los productos
producto(id: Long!)          # Producto por ID
productosPaged(page: Int = 1, size: Int = 10)  # Productos paginados

# Categorías
categorias                   # Todas las categorías
categoria(id: Long!)         # Categoría por ID
categoriasPaged(page: Int = 1, size: Int = 10) # Categorías paginadas

# Pedidos (solo queries: sin mutations ni subscriptions)
pedidos                      # Todos los pedidos → SOLO ADMIN
misPedidos                   # Los pedidos del usuario autenticado (claim JWT)
```

**Pedidos en GraphQL (vía MediatR, igual que REST):**

| Query | Auth | Handler CQRS |
| ----- | ---- | ------------ |
| `pedidos` | **ADMIN** (`AdminOnly`) | `GetAllPedidosListQuery` |
| `misPedidos` | Cualquier autenticado | `GetMyPedidosQuery(userId)` — userId del claim `NameIdentifier`, nunca pedidos ajenos |

```graphql
# Admin: todos los pedidos
query { pedidos { id userId estado total createdAt } }

# Usuario: solo los suyos
query { misPedidos { id estado total items { nombreProducto cantidad } } }
```

> ⚠️ Los pedidos **solo se leen** por GraphQL (consultas). Crear, actualizar
> y cancelar pedidos es cosa de REST (`POST/PUT /api/v1/pedidos...`).

**Ejemplo de Query: Obtener producto con solo nombre de categoría**

```graphql
query ObtenerProductoConCategoria($id: Long!) {
  producto(id: $id) {
    id
    nombre
    descripcion
    precio
    stock
    imagen
    categoria {
      nombre
    }
  }
}
```

**Variables:**

```json
{
  "id": 1
}
```

**Respuesta:**

```json
{
  "data": {
    "producto": {
      "id": 1,
      "nombre": "Laptop Dell XPS 15",
      "descripcion": "Portátil de alta gama con procesador Intel Core i7",
      "precio": 1299.99,
      "stock": 10,
      "imagen": "http://localhost:5031/storage/productos/laptop-dell-xps-15.jpg",
      "categoria": {
        "nombre": "Electrónica"
      }
    }
  }
}
```

> **Nota:** GraphQL soporta tanto **Queries**, **Mutations** y **Subscriptions** para notificaciones en tiempo real sobre Productos.

**Mutations disponibles (requieren token JWT con rol ADMIN):**

```graphql
# Productos (requiere ADMIN)

```

**Authorization:** Todas las mutations requieren header:
```
Authorization: Bearer <token_admin>
```

**Mutations de Productos (requieren ADMIN):**

```graphql
# Productos (requiere ADMIN)
createProducto(input: CreateProductoInput!): Producto
updateProducto(id: Long!, input: UpdateProductoInput!): Producto
deleteProducto(id: Long!): Boolean
```

**Input Types:**

```graphql
input CreateProductoInput {
  nombre: String!
  descripcion: String
  precio: Float!
  stock: Int!
  imagen: String
  categoriaId: Long!
}

input UpdateProductoInput {
  nombre: String
  descripcion: String
  precio: Float
  stock: Int
  imagen: String
  categoriaId: Long
}
```

**Ejemplo: Crear producto**

```graphql
mutation CrearProducto($input: CreateProductoInput!) {
  createProducto(input: $input) {
    id
    nombre
    precio
    stock
    categoria {
      nombre
    }
  }
}
```

**Headers:**

```json
{
  "Authorization": "Bearer eyJhbGciOiJIUzI1NiIs...",
  "Content-Type": "application/json"
}
```

**Variables:**

```json
{
  "input": {
    "nombre": "Laptop Dell XPS 15",
    "descripcion": "Portátil de alta gama",
    "precio": 1299.99,
    "stock": 10,
    "categoriaId": 1
  }
}
```

**Ejemplo de Respuesta:**

```json
{
  "data": {
    "createProducto": {
      "id": 1,
      "nombre": "Laptop Dell XPS 15",
      "precio": 1299.99,
      "stock": 10,
      "categoria": {
        "nombre": "Electrónica"
      }
    }
  }
}
```

**Ejemplo de Errores:**

```json
{
  "errors": [
    {
      "message": "El precio no puede ser negativo",
      "extensions": {
        "code": "CONFLICT"
      }
    }
  ]
}
```

**Subscriptions (GraphQL en tiempo real):**

```graphql
# Productos
subscription {
  onProductoCreado { productoId nombre precio stock }
  onProductoActualizado { productoId nombre precio stock }
  onProductoEliminado { productoId }
  onStockBajo { productoId nombre stockActual umbralStock }
}
```

**Conexión Subscripción:**
```
WS ws://localhost:5031/graphql

# Enviar:
{"type": "subscribe", "payload": {"query": "subscription { onProductoCreado { productoId nombre } }"}}
```

**Ejemplo de respuesta en tiempo real:**

```json
{
  "data": {
    "onProductoCreado": {
      "productoId": 10,
      "nombre": "Nuevo Producto",
      "precio": 99.99,
      "stock": 5,
      "createdAt": "2026-01-17T10:30:00Z"
    }
  }
}
```

---

## 👥 Usuarios Demo

| Usuario | Email              | Password    | Rol   |
| ------- | ------------------ | ----------- | ----- |
| admin   | admin@tienda.com   | Admin123!   | ADMIN |
| userdaw | userdaw@tienda.com | Userdaw123! | USER  |

**Nota:** Credenciales **unificadas**: las MISMAS en modo Custom e Identity (`SeedCredentials.cs`) — cumplen la política de Identity (≥8, mayúscula, minúscula y dígito), así que el modo solo determina el algoritmo del hash, no quién puede entrar. El seed crea los usuarios con el algoritmo correcto según el modo (ver [doc/17 §17.14.4](doc/17-jwt-authentication.md#17144-el-seed-condicional)).

**Login externo OAuth 2.0:** También puedes iniciar sesión con Google, GitHub o Microsoft (endpoints `/api/v1/auth/external/{provider}`). Los usuarios creados vía OAuth **no tienen contraseña**: en modo Custom se guarda un dummy hash `OAUTH-{Provider}` (el login normal fallará para ellos) y en modo Identity `PasswordHash` queda null. Ver [doc/17 §17.13](doc/17-jwt-authentication.md#1713-login-externo-con-oauth-20).

## 📝 Licencia

Este proyecto es un ejemplo educativo con fines didácticos.

## 👨‍💻 Autor

Codificado con :sparkling_heart: por [José Luis González Sánchez](https://joseluisgs.dev)

[![GitHub](https://img.shields.io/github/followers/joseluisgs?style=social)](https://github.com/joseluisgs)
[![GitHub](https://img.shields.io/github/stars/joseluisgs?style=social)](https://github.com/joseluisgs)

### Contacto

<p>
    <a href="https://joseluisgs.dev/" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/favicon.png" height="32">
    </a>&nbsp;
    <a href="https://github.com/joseluisgs" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/github.svg" height="32">
    </a>&nbsp;
    <a href="https://www.linkedin.com/in/JoseLuisGSDev" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/linkedin.png" height="32">
    </a>&nbsp;
    <a href="https://www.youtube.com/@joseluisgs" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/youtube.png" height="32">
    </a>&nbsp;
    <a href="https://x.com/JoseLuisGSDev" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/twitter.png" height="32">
    </a>&nbsp;
    <a href="https://www.instagram.com/joseluisgs.dev/" target="_blank">
        <img loading="lazy" src="https://raw.githubusercontent.com/joseluisgs/joseluisgs/master/images/social-icons/instagram.png" height="32">
    </a>
</p>

## Licencia de uso

Este repositorio está licenciado bajo **Creative Commons**. Por favor si compartes, usas o modificas este proyecto cita a su autor.

<a rel="license" href="https://creativecommons.org/licenses/by-nc-sa/4.0/deed.es"><img alt="Licencia de Creative Commons" style="border-width:0" src="https://i.creativecommons.org/l/by-nc-sa/4.0/88x31.png" /></a>
