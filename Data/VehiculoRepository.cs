using System.Data;
using DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Models;
using Microsoft.Data.SqlClient;

namespace DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.Data;

public sealed class VehiculoRepository
{
    private readonly string _connectionString;

    public VehiculoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("No se configuró la cadena DefaultConnection.");
    }

    public IEnumerable<Vehiculo> Listar()
    {
        var vehiculos = new List<Vehiculo>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_ListarVehiculos", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehiculos.Add(LeerVehiculo(reader));
        }

        return vehiculos;
    }

    public IEnumerable<Vehiculo> ListarPaginado(int pagina, int tamanoPagina)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_ListarVehiculosPaginado", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        command.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = tamanoPagina;

        connection.Open();
        return LeerLista(command);
    }

    public IEnumerable<Vehiculo> Buscar(string marca, string modelo)
    {
        var vehiculos = new List<Vehiculo>();
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_BuscarVehiculos", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca.Trim();
        command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo.Trim();

        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehiculos.Add(LeerVehiculo(reader));
        }

        return vehiculos;
    }

    public IEnumerable<Vehiculo> BuscarPaginado(string marca, string modelo, int pagina, int tamanoPagina)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_BuscarVehiculosPaginado", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca.Trim();
        command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo.Trim();
        command.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
        command.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = tamanoPagina;

        connection.Open();
        return LeerLista(command);
    }

    public int Contar(string marca, string modelo)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_ContarVehiculos", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = marca.Trim();
        command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = modelo.Trim();

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public Vehiculo? ObtenerPorId(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_ObtenerVehiculoPorId", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? LeerVehiculo(reader) : null;
    }

    public int Registrar(Vehiculo vehiculo)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_RegistrarVehiculo", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        AgregarDatos(command, vehiculo);

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public bool Actualizar(Vehiculo vehiculo)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_ActualizarVehiculo", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = vehiculo.Id;
        AgregarDatos(command, vehiculo);

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool Eliminar(int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("dbo.usp_EliminarVehiculo", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public bool Reservar(int id) => EjecutarCambioEstado("dbo.usp_ReservarVehiculo", id);

    public bool FinalizarReserva(int id) => EjecutarCambioEstado("dbo.usp_FinalizarReserva", id);

    private bool EjecutarCambioEstado(string procedimiento, int id)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(procedimiento, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void AgregarDatos(SqlCommand command, Vehiculo vehiculo)
    {
        command.Parameters.Add("@Placa", SqlDbType.VarChar, 10).Value = vehiculo.Placa.Trim();
        command.Parameters.Add("@Marca", SqlDbType.VarChar, 60).Value = vehiculo.Marca.Trim();
        command.Parameters.Add("@Modelo", SqlDbType.VarChar, 60).Value = vehiculo.Modelo.Trim();
        command.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
        command.Parameters.Add("@Precio", SqlDbType.Decimal).Value = vehiculo.Precio;
        command.Parameters["@Precio"].Precision = 10;
        command.Parameters["@Precio"].Scale = 2;
        command.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value = vehiculo.Estado;
    }

    private static List<Vehiculo> LeerLista(SqlCommand command)
    {
        var vehiculos = new List<Vehiculo>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            vehiculos.Add(LeerVehiculo(reader));
        }

        return vehiculos;
    }

    private static Vehiculo LeerVehiculo(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Placa = reader.GetString(reader.GetOrdinal("Placa")),
        Marca = reader.GetString(reader.GetOrdinal("Marca")),
        Modelo = reader.GetString(reader.GetOrdinal("Modelo")),
        Anio = reader.GetInt32(reader.GetOrdinal("Anio")),
        Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
        Estado = reader.GetString(reader.GetOrdinal("Estado"))
    };
}
