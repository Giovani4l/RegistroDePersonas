using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroDePersonas
{
    internal class Docente : Persona
    {
        //Atributos
        private string _especialidad;
        private string _materia;
        //Propiedades
        public string Especialidad { get => _especialidad; set => _especialidad = value; }
        public string Materia { get => _materia; set => _materia = value; }
        //Constructores
        public Docente() : base()
        {
            _especialidad = string.Empty;
            _materia = string.Empty;
        }
        public Docente(string nombre, int id, string apellidos, string telefono, string especialidad, string materia)
            : base(nombre, id, apellidos, telefono)
        {
            _especialidad = especialidad;
            _materia = materia;
        }
        //Métodos
        public override string ToString()
        {
            return base.ToString() + $", Especialidad: {_especialidad}, Materia: {_materia}";
        }


    }
}
