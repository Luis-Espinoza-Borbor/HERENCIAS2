using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HERENCIAS2.Database
{
    public static class BaseDatos
    {
        public static List<Clases.Persona> personas = new List<Clases.Persona>();
        public static List<Clases.Cliente> clientes = new List<Clases.Cliente>();
        public static List<Clases.Factura> Facturas = new List<Clases.Factura>();
        public static List<Clases.Articulo> Articulos = new List<Clases.Articulo>();


        public static Clases.Cliente GetClienteByCedula(string cedula)
        {
            return clientes.FirstOrDefault(c => c.Cedula == cedula);
        }

        public static Clases.Articulo GetArticuloByCodigo(string codigo)
        {
            return Articulos.FirstOrDefault(c => c.Codigo == codigo);
        }
    }
}
