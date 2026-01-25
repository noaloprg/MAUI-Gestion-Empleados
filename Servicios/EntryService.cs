using Gestion_empleados.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.Servicios
{
    internal class EntryService
    {
        public static bool ComprobarEntrysCompletos(List<Entry> listaEntradas)
        {
            var esCorrecto = true;
            foreach (var entrada in listaEntradas)
            {
                if (string.IsNullOrEmpty(entrada.Text)) esCorrecto = false;
            }
            return esCorrecto;
        }
        public static void RellenarEntrysEmpleado(Empleado e, List<Entry> listaEntradas, DatePicker dp)
        {
            listaEntradas[0].Text = e.apellido.ToString();
            listaEntradas[1].Text = e.oficio.ToString();
            listaEntradas[2].Text = e.salario.ToString();
            listaEntradas[3].Text = e.comision.ToString();
            dp.Date = e.fechaAlta.ToDateTime(TimeOnly.MinValue);

        }

        //el id se define despues para asi poder usar el metodo para crear (sin id) y actualizar  (con id)
        public static async Task<Empleado> GetEmpleadoDeEntry(int idDep, List<Entry> listaEntradas, DatePicker dp)
        {

            //si todos los campos estan completos se devuevle el empleado
            if (EntryService.ComprobarEntrysCompletos(listaEntradas))
            {
                return new Empleado
                {
                    apellido = listaEntradas[0].Text.ToUpper(),
                    oficio = listaEntradas[1].Text.ToUpper(),
                    salario = Convert.ToDecimal(listaEntradas[2].Text),
                    comision = Convert.ToDouble(listaEntradas[3].Text),
                    fechaAlta = DateOnly.FromDateTime(dp.Date),
                    idDepartamento = idDep
                };
            }
            else return null;

        }
    }
}
