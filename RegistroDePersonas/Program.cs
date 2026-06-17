using RegistroDePersonas;


List<Docente> docentes = new List<Docente>();
List<Alumno> alumnos = new List<Alumno>();

Archivos archivos = new Archivos();

docentes = archivos.ImportarDocentes("docentes.txt");
alumnos = archivos.ImportarAlumnos("alumnos.txt");

int opcion;

do
{
    Console.WriteLine("\n===== MENÚ PRINCIPAL =====");
    Console.WriteLine("1. Docentes");
    Console.WriteLine("2. Alumnos");
    Console.WriteLine("3. Salir");

    int.TryParse(Console.ReadLine(), out opcion);

    switch (opcion)
    {
        case 1:
            MenuDocentes();
            break;

        case 2:
            MenuAlumnos();
            break;

        case 3:
            archivos.GuardarDocentes(docentes, "docentes.txt");
            archivos.GuardarAlumnos(alumnos, "alumnos.txt");
            Console.WriteLine("Datos guardados...");
            break;
    }

} while (opcion != 3);


// ================= DOCENTES =================
void MenuDocentes()
{
    int op;
    do
    {
        Console.WriteLine("\n--- DOCENTES ---");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Mostrar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Volver");

        int.TryParse(Console.ReadLine(), out op);

        switch (op)
        {
            case 1:
                Docente d = new Docente();

                Console.Write("Nombre: ");
                d.Nombre = Console.ReadLine();

                Console.Write("Id: ");
                int.TryParse(Console.ReadLine(), out int idD);
                d.Id = idD;

                Console.Write("Apellidos: ");
                d.Apellidos = Console.ReadLine();

                Console.Write("Teléfono: ");
                d.Telefono = Console.ReadLine();

                Console.Write("Especialidad: ");
                d.Especialidad = Console.ReadLine();

                Console.Write("Materia: ");
                d.Materia = Console.ReadLine();

                docentes.Add(d);
                Console.WriteLine("Docente agregado.");
                break;

            case 2:
                Console.WriteLine("\nLista de docentes:");
                foreach (var doc in docentes)
                {
                    Console.WriteLine(doc.ToString());
                }
                break;

            case 3:
                Console.Write("Índice a eliminar: ");
                int.TryParse(Console.ReadLine(), out int indexD);

                if (indexD >= 0 && indexD < docentes.Count)
                {
                    docentes.RemoveAt(indexD);
                    Console.WriteLine("Eliminado.");
                }
                else
                {
                    Console.WriteLine("Índice inválido.");
                }
                break;
        }

    } while (op != 4);
}


// ================= ALUMNOS =================
void MenuAlumnos()
{
    int op;
    do
    {
        Console.WriteLine("\n--- ALUMNOS ---");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Mostrar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Volver");

        int.TryParse(Console.ReadLine(), out op);

        switch (op)
        {
            case 1:
                Alumno a = new Alumno();

                Console.Write("Nombre: ");
                a.Nombre = Console.ReadLine();

                Console.Write("Id: ");
                int.TryParse(Console.ReadLine(), out int idA);
                a.Id = idA;

                Console.Write("Apellidos: ");
                a.Apellidos = Console.ReadLine();

                Console.Write("Teléfono: ");
                a.Telefono = Console.ReadLine();

                Console.Write("Especialidad: ");
                a.Especialidad = Console.ReadLine();

                Console.Write("Matrícula: ");
                a.Matricula = Console.ReadLine();

                alumnos.Add(a);
                Console.WriteLine("Alumno agregado.");
                break;

            case 2:
                Console.WriteLine("\nLista de alumnos:");
                foreach (var alu in alumnos)
                {
                    Console.WriteLine(alu.ToString());
                }
                break;

            case 3:
                Console.Write("Índice a eliminar: ");
                int.TryParse(Console.ReadLine(), out int indexA);

                if (indexA >= 0 && indexA < alumnos.Count)
                {
                    alumnos.RemoveAt(indexA);
                    Console.WriteLine("Eliminado.");
                }
                else
                {
                    Console.WriteLine("Índice inválido.");
                }
                break;
        }

    } while (op != 4);
}
