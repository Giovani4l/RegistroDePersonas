using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroDePersonas
{
    internal class Persona
    {
        //Atributos
        private string _nombre;
        private int _id;
        private string _apellidos;
        private string _telefono;

        public string Nombre { get => _nombre; set => _nombre = value; }
        public int Id { get => _id; set => _id = value; }
        public string Apellidos { get => _apellidos; set => _apellidos = value; }
        public string Telefono { get => _telefono; set => _telefono = value; }

        //Constructores
        public Persona()
        {
            _nombre = string.Empty;
            _id = 0;
            _apellidos = string.Empty;
            _telefono = string.Empty;
        }
        public Persona(string nombre, int id, string apellidos, string telefono)
        {
            _nombre = nombre;
            _id = id;
            _apellidos = apellidos;
            _telefono = telefono;
        }
        //Métodos
        public override string ToString()
        {
            return $"Nombre: {_nombre}, ID: {_id}, Apellidos: {_apellidos}, Teléfono: {_telefono}";
        }
    }
}
