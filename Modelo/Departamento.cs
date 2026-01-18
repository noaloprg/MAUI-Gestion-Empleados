using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestion_empleados.Modelo
{
    internal class Departamento
    {
        //se autoincrementa
        public int id {  get; set; }
        public string nombre {  get; set; }
        public string localizacion { get; set; }

        public Departamento()
        {

        }

        public Departamento(int id, string nombre, string localizacion)
        {
            this.id = id;
            this.nombre = nombre;
            this.localizacion = localizacion;
        }

        public override bool Equals(object? obj)
        {
            return obj is Departamento departamento &&
                   id == departamento.id;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(id);
        }
    }
}
