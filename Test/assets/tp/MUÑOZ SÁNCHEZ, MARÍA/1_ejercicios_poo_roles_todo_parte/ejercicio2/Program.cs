

//TODO: Implementa las clases necesarias y la relación entre ellas para resolver el ejercicio
public class Estudiante
{
	public string Dni { get; private set; }
	public string Nombre { get; private set; }
	public int Edad { get; private set; }

	public Estudiante(string dni, string nombre, int edad)
	{
		Dni = dni;
		Nombre = nombre;
		Edad = edad;
	}

	public string ACadena()
    {
        return $"{Nombre} ({Edad} años)";
    }
}

public class Curso
{
	public Guid Id { get; }
	public string Nombre { get; private set; }
	public int Creditos { get; private set; }
	public int NumeroMaximoEstudiantes { get; private set; }
	public short EdadMinima { get; private set; }

	private List<Estudiante> _estudiantes = new();
	public List<Estudiante> EstudiantesMatriculados 
    { 
        get { return _estudiantes; } 
    }

	public Curso(string nombre, int creditos, int numeroMaximoEstudiantes, short edadMinima)
	{
		Id = Guid.NewGuid();
		Nombre = nombre;
		Creditos = creditos;
		NumeroMaximoEstudiantes = numeroMaximoEstudiantes;
		EdadMinima = edadMinima;
	}
	public bool Matricula(Estudiante estudiante)
	{
		Console.WriteLine($"Matriculando a {estudiante.Nombre}");
		if (_estudiantes.Count >= NumeroMaximoEstudiantes)
		{
			Console.WriteLine("Lo siento, ya no se pueden matricular más estudiantes, el curso está completo.");
			return false;
		}
		if (estudiante.Edad < EdadMinima)
		{
			Console.WriteLine("Lo siento, este estudiante no tiene la edad adecuada, debe ser mayor de 17 años.");			
			return false;
		}
		_estudiantes.Add(estudiante);
        Console.WriteLine("Estudiante matriculado exitosamente.");
        return true;	
	}

	public string ACadena()
    {
        string mensaje = $"Curso: {Nombre} Créditos: {Creditos} - {_estudiantes.Count} estudiantes matriculados";
        
        if (_estudiantes.Count > 0)
        {
            mensaje += "\nEstudiantes:";
            foreach (var est in _estudiantes)
            {
                mensaje += "\n- " + est.ACadena();
            }
        }
        return mensaje;
    }


}
public class Program
{
	public static void GestionMatricula()
	{
		Console.WriteLine("Ejercicio 2: Agregación Curso-Estudiantes (1 a muchos)\n");
		//TODO: Implementar la lógica de gestión de cursos y estudiantes
		
		Console.WriteLine("Creando curso independiente...");
			
		Curso c = new Curso("Programación", 6, 4, 17);
		
		Console.WriteLine(c.ACadena());

		Console.WriteLine("Matriculando estudiantes en el curso...");

		c.Matricula(new Estudiante("1A", "Ana García", 20));
		c.Matricula(new Estudiante("2B", "Luis Pérez", 19));
		c.Matricula(new Estudiante("3C", "María López", 21));

		Console.WriteLine("Curso después de las matriculaciones:");
		Console.WriteLine(c.ACadena());

		Console.WriteLine("Matriculando estudiantes en el curso...");

		c.Matricula(new Estudiante("4D", "Pedro Sanchez", 17));
		
		c.Matricula(new Estudiante("5E", "Marisa Rodríguez", 32));
		
		c.Matricula(new Estudiante("6F", "Rosa Palacios", 25));

		Console.WriteLine("Curso después de las matriculaciones:");
		Console.WriteLine(c.ACadena());
		Console.WriteLine("\nPresiona cualquier tecla para salir...");
		Console.ReadKey();
	}

	static void Main(string[] args)
	{
		GestionMatricula();
	}
}
