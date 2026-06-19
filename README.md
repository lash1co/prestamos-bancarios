# Sistema de Gestión de Préstamos Bancarios

Aplicación full stack desarrollada con ASP.NET Core 8, Entity Framework Core Code First, SQL Server y React con TypeScript.

La interfaz utiliza SignalR para actualizar automáticamente las solicitudes:

- Los administradores reciben avisos cuando un cliente crea o cancela una solicitud.
- Los clientes reciben avisos cuando su préstamo es aprobado o rechazado.
- SignalR únicamente notifica el cambio; el frontend vuelve a consultar la API mediante el hook HTTP existente para mantener SQL Server como fuente de verdad.

## Estructura

- `PrestamosBancariosBackend`: API y proyectos de arquitectura limpia.
- `PrestamosBancariosFrontend`: aplicación React con Vite.
- `docker-compose.yml`: ejecución conjunta de SQL Server, backend y frontend.

## Usuarios de desarrollo

| Rol | Correo | Contraseña |
|---|---|---|
| Admin | `admin@prestamos.com` | `Admin123!` |
| Customer | `cliente@prestamos.com` | `Customer123!` |

Estas credenciales son exclusivamente para desarrollo.

## Ejecutar todo con Docker Compose

Requisitos:

- Docker Desktop o Docker Engine.
- Docker Compose v2.

Desde la raíz del repositorio:

```powershell
docker compose up --build
```

Servicios disponibles:

| Servicio | Dirección |
|---|---|
| Frontend | http://localhost:8080 |
| Backend | http://localhost:8081 |
| Swagger | http://localhost:8081/swagger |
| Health check API | http://localhost:8081/health |
| SQL Server | localhost:1433 |

La API espera a SQL Server y aplica automáticamente las migraciones de Entity Framework Core. No es necesario ejecutar `dotnet ef database update` al utilizar Compose.

Para ejecutar en segundo plano:

```powershell
docker compose up --build -d
```

Para consultar los logs:

```powershell
docker compose logs -f
```

Para detener los contenedores conservando la base:

```powershell
docker compose down
```

Para detenerlos y eliminar también el volumen de SQL Server:

```powershell
docker compose down -v
```

### Variables de Docker Compose

El archivo `.env.example` de la raíz contiene los valores configurables:

```text
SQL_SA_PASSWORD
JWT_KEY
SQL_SERVER_PORT
BACKEND_PORT
FRONTEND_PORT
```

Para personalizarlos:

```powershell
Copy-Item .env.example .env
```

El archivo de ejemplo ya contiene valores funcionales para desarrollo local:

```env
SQL_SA_PASSWORD=Prestamos2026_Sql!Seguro
JWT_KEY=PrestamosBancarios_Jwt_2026_Clave_Segura_987654321
SQL_SERVER_PORT=1433
BACKEND_PORT=8081
FRONTEND_PORT=8080
```

Por tanto, para una prueba local es suficiente con copiarlo y ejecutar Compose:

```powershell
Copy-Item .env.example .env
docker compose up --build
```

Requisitos de las claves:

- `SQL_SA_PASSWORD`: mínimo 8 caracteres y combinación de mayúsculas, minúsculas, números y símbolos.
- `JWT_KEY`: mínimo 32 caracteres; se recomienda usar un valor largo y aleatorio.

Los valores incluidos son conocidos públicamente y solo deben utilizarse en desarrollo local. Para un ambiente compartido, pruebas desplegadas o producción deben reemplazarse por valores propios. Compose no iniciará si estas variables no están definidas. El archivo `.env` está excluido de Git.

### Levantar servicios específicos con Compose

Base de datos únicamente:

```powershell
docker compose up database
```

Base de datos y backend:

```powershell
docker compose up --build database backend
```

El frontend depende del backend; al solicitarlo, Compose iniciará también sus dependencias:

```powershell
docker compose up --build frontend
```

## Ejecutar los proyectos localmente

### Requisitos

- .NET SDK 8 o superior.
- SQL Server LocalDB o una instancia de SQL Server.
- Node.js 20.19 o superior.

### Backend

La conexión local se encuentra en `PrestamosBancariosBackend/appsettings.json`.

Crear o actualizar la base:

```powershell
cd PrestamosBancariosBackend
dotnet ef database update --project PrestamosBancarios.Infrastructure --startup-project PrestamosBancariosBackend.csproj
```

Antes de ejecutar la API, configure una clave JWT local sin almacenarla en `appsettings.json`.

Opción temporal para la terminal actual:

```powershell
$env:Jwt__Key="UnaClaveLocalSeguraDeAlMenos32Caracteres!"
```

Opción recomendada mediante .NET User Secrets:

```powershell
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "UnaClaveLocalSeguraDeAlMenos32Caracteres!"
```

Ejecutar la API:

```powershell
dotnet run
```

Direcciones locales:

- API: `https://localhost:7241`
- Swagger: `https://localhost:7241/swagger`

### Frontend

En otra terminal:

```powershell
cd PrestamosBancariosFrontend
npm install
npm run dev
```

Abrir:

```text
http://localhost:5173
```

Vite redirige automáticamente las solicitudes `/api` hacia `https://localhost:7241`. Si se necesita otra URL, copie `.env.example` como `.env` y cambie `VITE_API_URL`.

También redirige `/hubs` hacia el backend para mantener la conexión SignalR. En Docker, Nginx realiza el mismo proxy y habilita WebSocket.

## Compilar y probar individualmente

Backend:

```powershell
cd PrestamosBancariosBackend
dotnet build PrestamosBancariosBackend.slnx
dotnet test PrestamosBancariosBackend.slnx
```

Frontend:

```powershell
cd PrestamosBancariosFrontend
npm install
npm run build
```

## Construir imágenes Docker individualmente

Backend:

```powershell
docker build -t prestamos-bancarios-backend ./PrestamosBancariosBackend
```

Frontend:

```powershell
docker build -t prestamos-bancarios-frontend ./PrestamosBancariosFrontend
```

Para ejecutarlas correctamente en conjunto con SQL Server se recomienda utilizar `docker compose`, ya que este configura la red, cadenas de conexión, variables y orden de arranque.

## Seguridad

- JWT con políticas separadas para `Admin` y `Customer`.
- Contraseñas protegidas con PBKDF2-SHA256.
- Los clientes solo acceden a sus propios préstamos.
- Solo administradores pueden crear clientes y decidir solicitudes.
- Las decisiones usan transacción y concurrencia optimista.
- Los secretos productivos deben suministrarse mediante variables de entorno o un almacén de secretos.

## Archivos sensibles excluidos de Git

El `.gitignore` excluye, entre otros:

- `.env` y sus variantes, conservando únicamente `.env.example`.
- `bin`, `obj`, `dist`, `node_modules` y archivos generados de TypeScript.
- resultados de pruebas y cobertura.
- configuración local de IDE.
- certificados, claves privadas y almacenes de claves.
- archivos locales de bases de datos y copias de seguridad.
- `secrets.json` y archivos `appsettings.Local.json`.

Si un secreto fue agregado a Git antes de incluirlo en `.gitignore`, debe retirarse también del índice con `git rm --cached <archivo>` y rotarse si llegó a publicarse.
