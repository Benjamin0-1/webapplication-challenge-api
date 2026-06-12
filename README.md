Una API REST construida con ASP.NET Core (.NET 10) que utiliza Entity Framework Core con SQLite en modo in-memory, autenticación JWT, FluentValidation y pruebas de integración. El proyecto es completamente autocontenido, por lo que no requiere instalación de base de datos ni configuración externa para ejecutarse localmente.

El repositorio se clona con `git clone https://github.com/Benjamin0-1/webapplication-challenge.git` y luego se accede al directorio con `cd webapplication-api`. Posteriormente, la API se ejecuta con `dotnet run --project Api`, lo cual levanta el servidor en `http://localhost:5111`. Opcionalmente, las pruebas se ejecutan con `dotnet test`.

La API expone un endpoint de autenticación `POST /api/v1/auth/login`, que recibe un JSON con email y password (por ejemplo `executive@test.com` y `Admin1234!`) y devuelve un JWT con su fecha de expiración. Este token debe enviarse en el header `Authorization: Bearer <token>` para acceder a los endpoints protegidos.

Los endpoints principales para ejecutivos incluyen `GET /api/v1/executive/clientes`, `GET /api/v1/executive/clientes/estatus/{estatus}`, `POST /api/v1/executive/clientes` y `PUT /api/v1/executive/clientes/{id}/estatus`.

La base de datos utiliza SQLite en memoria mediante `DataSource=:memory:`, lo que significa que no requiere instalación, se crea automáticamente al iniciar la aplicación, el esquema se genera con `EnsureCreated()`, los datos se insertan mediante seeders y toda la información se pierde al detener la aplicación.

Al iniciar el sistema se generan automáticamente tipos de cliente (Regular y Premium), un ejecutivo (`executive@test.com` con contraseña `Admin1234!`) y usuarios como `ana.martinez@test.com` y `luis.torres@test.com` con contraseña `Password123!`.

Las pruebas de integración levantan la API en memoria, crean la base de datos automáticamente, ejecutan seeders y consumen endpoints HTTP reales sin dependencias externas.

La arquitectura se divide en Api (controllers, services, DTOs, helpers y filtros), Shared (entidades EF Core, DbContext, enums y seeders) y Test (pruebas de integración con WebApplicationFactory).

La configuración JWT se define en `appsettings.json` con Secret, Issuer y Audience, aunque en tests estos valores se sobrescriben automáticamente.

El sistema está diseñado para desarrollo y testing, no para producción sin una base de datos persistente, y utiliza tecnologías como ASP.NET Core .NET 10, Entity Framework Core, SQLite in-memory, JWT Authentication, FluentValidation y xUnit, con posibles mejoras futuras como roles avanzados, base de datos persistente, refresh tokens, Docker, versionado de API y logging con Serilog.


<img width="738" height="773" alt="image" src="https://github.com/user-attachments/assets/80348760-d3e8-48ad-9c3f-64d159f4c3e0" />

<img width="784" height="746" alt="image" src="https://github.com/user-attachments/assets/ee9c8afa-41fd-4387-ab57-4488ad01df2e" />
<img width="867" height="832" alt="image" src="https://github.com/user-attachments/assets/af5a9ea8-8fba-4895-bd31-2ce0cb6135ba" />
<img width="822" height="768" alt="image" src="https://github.com/user-attachments/assets/0bf399bf-16cd-4db9-878c-2ef5822a4d02" />

