using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

using Gestion_empleados.DAO;
using Gestion_empleados.Modelo;
using Microsoft.Data.Sqlite;

namespace Gestion_empleados.Servicios
{
    class DAOService
    {
        //CONEXION
        private const string NOMBRE_BD = "empresa.db";

        public static string rutaBD = Path.Combine(FileSystem.AppDataDirectory, NOMBRE_BD);

        private static string stringConexion = $"Data Source={rutaBD}";
        public static SqliteConnection GetConexion()
        {
            return new SqliteConnection(stringConexion);
        }


        //GET
        public static async Task<List<Empleado>> GetAllEmpleados()

        {
            int id;
            string apellido;
            string oficio;
            decimal salario;
            double comision;
            DateOnly fechaAlta;
            string fechaTexto;
            int idDep;

            var listaEmpleados = new List<Empleado>();

            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();

                using (var command = new SqliteCommand(DAOEmpleados.GetAllEmpleadosSQL(), conexion))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            id = reader.GetInt32(0);
                            apellido = reader.GetString(1);
                            oficio = reader.GetString(2);
                            salario = reader.GetDecimal(3);
                            comision = reader.GetDouble(4);
                            idDep = reader.GetInt32(6);

                            //fecha
                            fechaTexto = reader.GetString(5);
                            fechaAlta = FechasService.ObtenerFechaFormateadaDesdeTexto(fechaTexto);

                            listaEmpleados.Add(new Empleado(id, apellido, oficio, salario, comision, fechaAlta, idDep));

                        }
                    }
                }
            }
            return listaEmpleados;
        }
        public static async Task<List<Departamento>> GetAllDepartamentos()

        {
            int id;
            string nombre;
            string localizacion;

            var listaDepartamentos = new List<Departamento>();

            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();

                using (var command = new SqliteCommand(DAODepartamentos.GetAllDepartamentos(), conexion))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (reader.Read())
                        {
                            id = reader.GetInt32(0);
                            nombre = reader.GetString(1);
                            localizacion = reader.GetString(2);

                            listaDepartamentos.Add(new Departamento(id, nombre, localizacion));

                        }
                    }
                }
            }
            return listaDepartamentos;
        }

        //INSERTAR Y BORRAR
        public static async Task<int> EliminarEmpleado(int id)
        {
            int borrado = -1;
            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();

                using (var command = new SqliteCommand(DAOEmpleados.RemoveEmpleadoSQL(), conexion))
                {
                    command.Parameters.AddWithValue("@id", id);
                    //la consutla hace RETURNING id asi que si que se puede usar ExectuteScalar
                    var resultado = await command.ExecuteScalarAsync();

                    if (resultado != null)
                    {
                        borrado = Convert.ToInt32(resultado);
                    }
                }
            }
            return borrado;
        }

        public static async Task<int> CreateEmpleado(Empleado emp)
        {
            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();

                using (var command = new SqliteCommand(DAOEmpleados.CreateEmpleadoSQL(), conexion))
                {
                    command.Parameters.AddWithValue("@apellido", emp.apellido);
                    command.Parameters.AddWithValue("@oficio", emp.oficio);
                    command.Parameters.AddWithValue("@salario", emp.salario);
                    command.Parameters.AddWithValue("@comision", emp.comision);
                    command.Parameters.AddWithValue("@fechaAlta", emp.fechaAlta);
                    command.Parameters.AddWithValue("@idDpto", emp.idDepartamento);

                    int id = Convert.ToInt32(await command.ExecuteScalarAsync());

                    return id;
                }
            }
        }

        public static async void ActualizarEmpleado(Empleado emp)
        {
            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();
                using (var command = new SqliteCommand(DAOEmpleados.UpdateEmpleadoSQL(), conexion))
                {
                    command.Parameters.AddWithValue("@apellido", emp.apellido);
                    command.Parameters.AddWithValue("@oficio", emp.oficio);
                    command.Parameters.AddWithValue("@salario", emp.salario);
                    command.Parameters.AddWithValue("@comision", emp.comision);
                    command.Parameters.AddWithValue("@fechaAlta", emp.fechaAlta);
                    command.Parameters.AddWithValue("@idDpto", emp.idDepartamento);
                    command.Parameters.AddWithValue("@id", emp.id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        private static string CreacionString()
        {
            return DAODepartamentos.CreateDepartamentoSQL() + DAOEmpleados.CreateEmpleadosSQL();
        }
        private static string InsertString()
        {
            return DAOEmpleados.InsertEmpleadosSQL() + DAODepartamentos.InsertDepartamentosql();
        }


        //OPERACIONES INICIALES SOBRE LA BD
        public static async Task InsertarDatosBase()
        {
            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();

                using (var command = new SqliteCommand(InsertString(), conexion))
                {
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
        public static async Task CrearTablas()
        {
            if (!File.Exists(rutaBD))
            {

                using (var conexion = GetConexion())
                {
                    await conexion.OpenAsync();

                    using (var command = new SqliteCommand(CreacionString(), conexion))
                    {
                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
        }

        public static async Task EliminarTablas()
        {
            string query = "DROP TABLE IF EXISTS empleados";
            string queryDepartamentos = "DROP TABLE IF EXISTS empleados";

            using (var conexion = GetConexion())
            {
                await conexion.OpenAsync();
                using (var command = new SqliteCommand(query, conexion))
                {
                    await command.ExecuteNonQueryAsync();
                   
                    command.CommandText = queryDepartamentos;

                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}