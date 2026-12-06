# Sistema de Gestión de Vehículos

Aplicación web para mantener un catálogo de vehículos y administrar su disponibilidad. Permite registrar los datos, buscar por marca y modelo, editar y eliminar vehículos, además de reservarlos y finalizar sus reservas.

## Funciones

- CRUD de vehículos.
- Búsqueda parcial por marca y modelo.
- Listado paginado con ocho vehículos por página.
- Validación de placa, marca, modelo, año, precio y estado.
- Reserva de vehículos disponibles y finalización de reservas activas.
- Mensajes de resultado y confirmación antes de eliminar.

## Tecnologías

- ASP.NET Core MVC con .NET 9
- SQL Server
- ADO.NET con `Microsoft.Data.SqlClient`
- Procedimientos almacenados

## Configuración

1. Ejecuta [`SQL/01_BaseDatosYProcedimientos.sql`](SQL/01_BaseDatosYProcedimientos.sql) en SQL Server Management Studio para preparar `BDVEHICULOS2026`.
2. Revisa la cadena `DefaultConnection` en `appsettings.json` y ajústala al nombre de tu instancia.

La cadena incluida utiliza LocalDB de Windows:

```text
Server=(localdb)\MSSQLLocalDB;Database=BDVEHICULOS2026;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
```

Para SQL Server Express puedes usar `Server=.\SQLEXPRESS`. Si la instancia utiliza autenticación de SQL Server, configura sus credenciales en la cadena de conexión.

## Ejecución

Desde la carpeta del proyecto ejecuta:

```bash
dotnet restore
dotnet run
```

Abre en el navegador la dirección local que muestra la terminal.

## Rutas principales

| Ruta | Método | Función |
| --- | --- | --- |
| `/Vehiculo` | GET | Lista los vehículos. |
| `/Vehiculo?pagina=2` | GET | Muestra otra página del listado. |
| `/Vehiculo/Buscar?marca=...&modelo=...` | GET | Filtra por marca y modelo. |
| `/Vehiculo/Detalle/{id}` | GET | Muestra el detalle y las acciones disponibles. |
| `/Vehiculo/Reservar/{id}` | POST | Cambia el estado de Disponible a Reservado. |
| `/Vehiculo/FinalizarReserva/{id}` | POST | Devuelve a Disponible un vehículo Reservado. |

## Procedimientos almacenados

- `usp_ListarVehiculos`
- `usp_ListarVehiculosPaginado`
- `usp_ObtenerVehiculoPorId`
- `usp_BuscarVehiculos`
- `usp_BuscarVehiculosPaginado`
- `usp_ContarVehiculos`
- `usp_RegistrarVehiculo`
- `usp_ActualizarVehiculo`
- `usp_EliminarVehiculo`
- `usp_ReservarVehiculo`
- `usp_FinalizarReserva`

La reserva se realiza solo si el estado actual es `Disponible`. La finalización se realiza solo si el vehículo está `Reservado`.

## Organización

- `Controllers`: acciones para el listado, búsqueda, detalle, mantenimiento y reserva.
- `Data`: conexión SQL Server y llamadas a procedimientos.
- `Models`: modelo `Vehiculo` y validaciones.
- `SQL`: creación de base de datos, tabla y procedimientos.
- `Views/Vehiculo`: páginas y formularios.

**Autor:** Willian Roy Canazas Rosas
