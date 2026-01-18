using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.DAO
{
    internal class DAOEmpleados
    {
        public static string CreateEmpleadosSQL()
        {
            return "CREATE TABLE empleados (" +
                "idEmp INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "apellido TEXT, " +
                "oficio TEXT, " +
                "salario DECIMAL, " +
                "comision REAL, " +
                "fecha_alta TEXT, " +
                "idDpto INTEGER); ";
        }
        public static string InsertEmpleadosSQL()
        {
            // Usamos el mismo formato: un solo INSERT con muchos grupos de VALUES
            return "INSERT INTO empleados (apellido, oficio, salario, comision, fecha_alta, idDpto) VALUES " +
                "('SANCHEZ', 'PRESIDENTE',4342, 0.0, '17/11/1991', 1)," +
                "('ARROYO', 'ANALISTA', 1234, 0.0, '01/07/1992', 2)," +
                "('SALA', 'VENDEDOR', 7896, 160.0, '28/09/1991', 3)," +
                "('JIMENEZ', 'DIRECTOR', 103232, 0.0, '02/04/1991', 4)," +
                "('MARTÍN', 'VENDEDOR', 4592, 102.0, '28/09/1991', 3)," +
                "('GARCÍA', 'OFICINISTA', 3754, 0.0, '10/05/1992', 1);";
        }


        public static string GetAllEmpleadosSQL()
        {
            return "SELECT idEmp, apellido, oficio, salario, comision, fecha_alta, idDpto FROM empleados";
        }

        public static string RemoveEmpleadoSQL()
        {
            return "DELETE FROM empleados WHERE idEmp = @id RETURNING idEmp";
        }

        public static string UpdateEmpleadoSQL()
        {
            return "UPDATE empleados " +
                "SET apellido = @apellido, " +
                "oficio = @oficio, " +
                "salario = @salario, " +
                "comision = @comision, " +
                "fecha_alta = @fechaAlta " +
                "WHERE idEmp = @id";
        }

        public static string CreateEmpleadoSQL()
        {
            return "INSERT INTO empleados(apellido, oficio, salario, comision, fecha_alta, idDpto) " +
                "VALUES (@apellido, @oficio, @salario, @comision, @fechaAlta, @idDpto) " +
                "RETURNING idEmp";
        }
    }
}
