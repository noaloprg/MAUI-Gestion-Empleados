using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.Servicios
{
    public class FechasService
    {
        private const string FORMATO_FECHA = "dd/MM/yyyy";
        private const string FORMATO_FECHA_SALIDA = "dd-MM-yyyy";

        //ERRROR  System.FormatException: 'String '1991-04-02' was not recognized as a valid DateOnly.'
        public static DateOnly ObtenerFechaFormateadaDesdeTexto(string fechaTexto)

        {

            DateOnly fechaAlta;
            //si da error al intenetar parsear el formato fecha diferentes es que esta viniendo una fecha formato estandar
            if (!DateOnly.TryParseExact(fechaTexto, FORMATO_FECHA, out fechaAlta))
            {
                fechaAlta = DateOnly.FromDateTime(DateTime.Parse(fechaTexto));
            }

            return fechaAlta;
        }

        public static string ObtenerStringDesdeFecha(DateOnly fecha)
        {
            return fecha.ToString(FORMATO_FECHA_SALIDA);
        }
    }
}
