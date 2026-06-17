using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroDePersonas
{
    internal class Alumno : Persona
    {
        //Atributos
        private string _especialidad;
        private string _matricula;
        //Propiedades
        public string Especialidad { get => _especialidad; set => _especialidad = value; }
        public string Matricula { get => _matricula; set => _matricula = value; }
        //Constructores
        public Alumno() : base()
        {
            _especialidad = string.Empty;
            _matricula = string.Empty;
        }
        public Alumno(string nombre, int id, string apellidos, string telefono, string especialidad, string matricula)
            : base(nombre, id, apellidos, telefono)
        {
            _especialidad = especialidad;
            _matricula = matricula;
        }
        //Métodos
        public override string ToString()
        {
            return base.ToString() + $", Especialidad: {_especialidad}, Matrícula: {_matricula}";
        }
    }
}
