# Sistema de Gestión de Vehículos

Aplicación web para mantener un catálogo de vehículos y administrar su disponibilidad. Permite registrar, buscar, editar y eliminar vehículos, además de reservarlos y finalizar sus reservas.

## Funciones

- CRUD de vehículos.
- Búsqueda parcial por marca y modelo.
- Listado paginado con ocho vehículos por página.
- Validación de placa, marca, modelo, año, precio y estado.
- Reserva solo para vehículos disponibles y finalización de reservas activas.
- Confirmación antes de eliminar y mensajes de resultado.

## Tecnologías

- ASP.NET Core MVC con .NET 9
- SQL Server
- ADO.NET con `Microsoft.Data.SqlClient`
- Procedimientos almacenados
- Docker Compose para ejecutar la aplicación y la base de datos

## Iniciar con Docker

Docker Compose prepara SQL Server, ejecuta el script de la base de datos y levanta la aplicación web.

1. Inicia Docker Desktop.
2. En PowerShell, desde esta carpeta, copia el archivo de ejemplo:

   ```powershell
   Copy-Item .env.example .env
   ```

3. Abre `.env` y cambia `MSSQL_SA_PASSWORD` por una contraseña propia que cumpla la política de SQL Server. No compartas ni subas ese archivo.
4. Ejecuta:

   ```powershell
   docker compose up --build -d
   ```

5. Cuando los contenedores estén listos, abre [http://localhost:8080](http://localhost:8080).

Para ver el estado de los servicios usa `docker compose ps`. Para detenerlos sin borrar los datos, ejecuta `docker compose down`. La base se conserva en un volumen de Docker.

## Ejecutar localmente

Si ejecutas la aplicación fuera de Docker:

1. Ejecuta [`SQL/01_BaseDatosYProcedimientos.sql`](SQL/01_BaseDatosYProcedimientos.sql) en SQL Server Management Studio.
2. Revisa `DefaultConnection` en `appsettings.json` y ajústala a tu instancia.
3. Desde la carpeta del proyecto ejecuta:

   ```powershell
   dotnet restore
   dotnet run
   ```

La cadena incluida utiliza LocalDB de Windows:

```text
Server=(localdb)\MSSQLLocalDB;Database=BDVEHICULOS2026;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

## Rutas principales

| Ruta | Método | Función |
| --- | --- | --- |
| `/Vehiculo` | GET | Lista los vehículos. |
| `/Vehiculo?pagina=2` | GET | Muestra otra página del listado. |
| `/Vehiculo/Buscar?marca=...&modelo=...&pagina=2` | GET | Filtra por marca y modelo. |
| `/Vehiculo/Detalle/{id}` | GET | Muestra el detalle y las acciones disponibles. |
| `/Vehiculo/Reservar/{id}` | POST | Cambia el estado de Disponible a Reservado. |
| `/Vehiculo/FinalizarReserva/{id}` | POST | Devuelve a Disponible un vehículo Reservado. |

## Procedimientos almacenados

- `usp_ListarVehiculos` y `usp_ListarVehiculosPaginado`
- `usp_ObtenerVehiculoPorId`
- `usp_BuscarVehiculos`, `usp_BuscarVehiculosPaginado` y `usp_ContarVehiculos`
- `usp_RegistrarVehiculo`, `usp_ActualizarVehiculo` y `usp_EliminarVehiculo`
- `usp_ReservarVehiculo` y `usp_FinalizarReserva`

La reserva se realiza solo si el estado actual es `Disponible`. La finalización se realiza solo si el vehículo está `Reservado`.

## Organización

- `Controllers`: acciones para el listado, búsqueda, detalle, mantenimiento y reserva.
- `Data`: conexión a SQL Server y llamadas a procedimientos.
- `Models`: modelo `Vehiculo` y validaciones.
- `SQL`: creación de base de datos, tabla y procedimientos.
- `Views/Vehiculo`: páginas y formularios.

**Autor:** Willian Roy Canazas Rosas
