using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.Modelo
{
    internal class Empleado
    {
        //se autoincrementa
        public int id { get; set; }
        public string apellido { get; set; }
        public string oficio { get; set; }
        public decimal salario { get; set; }
        public double comision { get; set; }
        public DateOnly fechaAlta { get; set; }
        public int idDepartamento { get; set; }

        public Empleado(int id, string apellidos, string oficio, decimal salario, double comision, DateOnly fechaAlta, int idDepartamento)
        {
            this.id = id;
            this.apellido = apellidos;
            this.oficio = oficio;
            this.salario = salario;
            this.comision = comision;
            this.fechaAlta = fechaAlta;
            this.idDepartamento = idDepartamento;
        }



        public Empleado() { }

        public override bool Equals(object? obj)
        {
            return obj is Empleado empleado &&
                   id == empleado.id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(id);
        }
    }
}
