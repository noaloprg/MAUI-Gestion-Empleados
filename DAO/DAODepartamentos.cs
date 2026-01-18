using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.Servicios
{
    class DAODepartamentos
    {
        public static string CreateDepartamentoSQL()
        {
            return "CREATE TABLE departamentos (" +
                "idDpto INTEGER PRIMARY KEY AUTOINCREMENT, " +
                "nombre TEXT, " +
                "localizacion TEXT); ";
        }
        public static string InsertDepartamentosql()
        {
            return "INSERT INTO departamentos(nombre, localizacion) VALUES " +
                "('CONTABILIDAD', 'MADRID'), " +
                "('VENTAS', 'BARCELONA'), " +
                "('I+D', 'VALENCIA'), " +
                "('PRODUCCION', 'SEVILLA'), " +
                "('MARKETING', 'BILBAO'); ";
        }

        public static string GetAllDepartamentos()
        {
            return "SELECT idDpto, nombre, localizacion FROM departamentos";
        }

    }
}
