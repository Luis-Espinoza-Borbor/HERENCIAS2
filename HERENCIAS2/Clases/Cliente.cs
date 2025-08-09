using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HERENCIAS2.Clases
{
    public class Cliente : Persona
    {
        private string direccion;
        private string ciudad;
        public Cliente(string cedula, string nombres, string apellidos, string email, string telefono, string direccion, string ciudad)
            : base(cedula, nombres, apellidos, email, telefono)
        {
            this.direccion = direccion;
            this.ciudad = ciudad;
            Database.BaseDatos.clientes.Add(this);
        }
        public string Direccion { get => direccion; }
        public string Ciudad { get => ciudad; }
        public void ImprimirCliente()
        {
            imprimirPersonas();
            Console.WriteLine($"Dirección: {direccion}");
            Console.WriteLine($"Ciudad: {ciudad}");


        }
    }

}
