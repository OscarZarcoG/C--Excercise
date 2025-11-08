using static System.Runtime.InteropServices.JavaScript.JSType;

namespace test_EduUTVT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Curso cursoMatematicas = new Curso("Matemáticas");
            Console.WriteLine();
           
            
            Console.WriteLine("Estudiantes Agregados:");
            cursoMatematicas.AgregarEstudiante(new Estudiante("Ana García", 19, 9.5m));
            cursoMatematicas.AgregarEstudiante(new Estudiante("Carlos López", 20, 10.0m));
            cursoMatematicas.AgregarEstudiante(new Estudiante("Oscar Zarco", 20, 6.5m));
            cursoMatematicas.AgregarEstudiante(new Estudiante("Daniel González", 20, 7.5m));


            Console.WriteLine();
            Console.WriteLine($"\n\n");


            Console.WriteLine("Lista de Estudiantes:");
            cursoMatematicas.MostrarEstudiantes();
            Console.WriteLine($"\n\n");


            // mejores 
            var mejoresEstudiantes = cursoMatematicas.ObtenerMejoresEstudiantes();
            if (mejoresEstudiantes.Count > 0)
            {
                Console.WriteLine("Mejores Estudiantes:");
                foreach (var estudiante in mejoresEstudiantes)
                {
                   
                    Console.WriteLine($"{estudiante.Name} - Promedio: {estudiante.Promedio:F2}");
                }
            }
            else
            {
                Console.WriteLine("No hay estudiantes con promedio mayor o igual a 8.0");
            }
            Console.WriteLine();
            Console.WriteLine($"\n\n");



            // reprobados
            var estudiantesReprobados = cursoMatematicas.ObtenerEstudiantesReprobados();
            if (estudiantesReprobados.Count > 0)
            {
                Console.WriteLine("Reprobados:");
                foreach (var estudiante in estudiantesReprobados)
                {
                    
                    Console.WriteLine($"{estudiante.Name} - Promedio: {estudiante.Promedio:F2}");
                    
                }
                Console.WriteLine($"\n\n");
            }
            else
            {
                Console.WriteLine("Todos los estudiantes tienen promedio > 8.0");
            }
           
        }
    }

    public abstract class Persona
    {
        public Guid Id { get; private set; }
        public string Name { get; set; } = "Default Name";

        private int _age;
        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Age cannot be negative");
                }
                _age = value;
            }
        }

        public Persona()
        {
            Id = Guid.NewGuid();
        }

        public abstract void MostrarInfo();
    }

    public class Estudiante : Persona
    {
        public decimal Promedio { get; set; }

        public Estudiante(string name, int age, decimal promedio)
        {
            this.Name = name;
            this.Age = age;
            this.Promedio = promedio;
        }

        public override void MostrarInfo()
        {
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombre: {Name}");
            Console.WriteLine($"Edad: {Age}");
            Console.WriteLine($"Promedio: {Promedio:F2}");
        }
    }

    public class Curso
    {
        public string NombreCurso { get; set; }
        public List<Estudiante> ListaEstudiantes { get; private set; }
        private const decimal PROMEDIO_MINIMO = 8.0m;

        public Curso(string nombreCurso)
        {
            NombreCurso = nombreCurso;
            ListaEstudiantes = new List<Estudiante>();
        }

        public void AgregarEstudiante(Estudiante estudiante)
        {
            ListaEstudiantes.Add(estudiante);
            Console.WriteLine($"{estudiante.Name}");
        }

        public void MostrarEstudiantes()
        {
            if (ListaEstudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            foreach (var estudiante in ListaEstudiantes)
            {
                estudiante.MostrarInfo();
            }
        }

        public List<Estudiante> ObtenerMejoresEstudiantes()
        {
            return ListaEstudiantes
                .Where(e => e.Promedio >= PROMEDIO_MINIMO)
                .OrderByDescending(e => e.Promedio)
                .ToList();
        }

        public List<Estudiante> ObtenerEstudiantesReprobados()
        {
            return ListaEstudiantes
                .Where(e => e.Promedio < PROMEDIO_MINIMO)
                .OrderBy(e => e.Promedio)
                .ToList();
        }

        public (decimal promedioGrupo, List<Estudiante> estudiantesDestacados) PromedioGrupo()
        {
            if (ListaEstudiantes.Count == 0)
            {
                return (0, new List<Estudiante>());
            }

            decimal promedioGrupo = ListaEstudiantes.Average(e => e.Promedio);

            var estudiantesDestacados = ListaEstudiantes
                .Where(e => e.Promedio >= promedioGrupo)
                .OrderByDescending(e => e.Promedio)
                .ToList();

            return (promedioGrupo, estudiantesDestacados);
        }
    }
}
