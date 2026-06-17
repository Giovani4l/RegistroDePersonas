using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegistroDePersonas
{
    internal class Archivos
    {
        //Metodo para almacenar en un archivo de texto  la informacion de los docentes
        public void GuardarDocentes(List<Docente> docentes, string rutaArchivo)
        {
            using (StreamWriter writer = new StreamWriter(rutaArchivo))
            {
                foreach (var docente in docentes)
                {
                    writer.WriteLine($"{docente.Nombre}|{docente.Id}|{docente.Apellidos}|{docente.Telefono}|{docente.Especialidad}|{docente.Materia}");
                }
            }
        }
        //Metodo para almacenar en un archivo de texto  la informacion de los alumnos
        public void GuardarAlumnos(List<Alumno> alumnos, string rutaArchivo)
        {
            using (StreamWriter writer = new StreamWriter(rutaArchivo))
            {
                foreach (var alumno in alumnos)
                {
                    writer.WriteLine($"{alumno.Nombre}|{alumno.Id}|{alumno.Apellidos}|{alumno.Telefono}|{alumno.Especialidad}|{alumno.Matricula}");
                }
            }
        }
        //Metodo para importar la informacion de los docentes desde un archivo de texto
        public List<Docente> ImportarDocentes(string rutaArchivo)
        {
            List<Docente> docentes = new List<Docente>();
            if (!File.Exists(rutaArchivo))
            {
                return docentes;
            }
            using (StreamReader reader = new StreamReader(rutaArchivo))
            {
                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    string[] partes = linea.Split('|');
                    if (partes.Length < 6)
                    {
                        continue;
                    }

                    if (!int.TryParse(partes[1], out int id))
                    {
                        continue;
                    }

                    docentes.Add(new Docente(partes[0], id, partes[2], partes[3], partes[4], partes[5]));
                }
            }
            return docentes;
        }
        //Metodo para importar la informacion de los alumnos desde un archivo de texto
        public List<Alumno> ImportarAlumnos(string rutaArchivo)
        {
            List<Alumno> alumnos = new List<Alumno>();
            if (!File.Exists(rutaArchivo))
            {
                return alumnos;
            }
            using (StreamReader reader = new StreamReader(rutaArchivo))
            {
                string linea;
                while ((linea = reader.ReadLine()) != null)
                {
                    string[] partes = linea.Split('|');
                    if (partes.Length < 6)
                    {
                        continue;
                    }

                    if (!int.TryParse(partes[1], out int id))
                    {
                        continue;
                    }

                    alumnos.Add(new Alumno(partes[0], id, partes[2], partes[3], partes[4], partes[5]));
                }
            }
            return alumnos;
        }
    }
}
