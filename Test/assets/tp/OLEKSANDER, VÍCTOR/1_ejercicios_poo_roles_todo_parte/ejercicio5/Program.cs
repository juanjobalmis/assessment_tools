
//TODO: Implementa las clases necesarias y la relación entre ellas para resolver el ejercicio

public class Animal
{
    public Guid Id { get; }
    public string Nombre { get; }
    public string Especie { get; }
    public int Edad { get; set; }

    private bool _asignado;

    public Animal(string nombre, string especie, int edad)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Especie = especie;
        Edad = edad;
        _asignado = false;
    }

    public bool EstaAsignado() => _asignado;

    public void Asigna() => _asignado = true;
    public void Libera() => _asignado = false;

    public string ACadena()
    {
        string textoEstado = _asignado ? "Asignado" : "No asignado";
        return $"Animal: {Nombre} ({Especie}) - {Edad} años\n  Estado: {textoEstado}";
    }
}

public class Cuidador
{
    public string Dni { get; }
    public string Nombre { get; }
    public int NumeroMaximoMascotas { get; }
    public string Especialidad { get; }

    public int NumeroMascotasAsignadas { get; private set; }

    public Cuidador(string dni, string nombre, int maxMascotas, string especialidad)
    {
        Dni = dni;
        Nombre = nombre;
        NumeroMaximoMascotas = maxMascotas;
        Especialidad = especialidad;
        NumeroMascotasAsignadas = 0;
    }

    public bool AsignaMascotaSiDisponible()
    {
        if (NumeroMascotasAsignadas < NumeroMaximoMascotas)
        {
            NumeroMascotasAsignadas++;
            return true;
        }
        return false;
    }

    public void Libera()
    {
        if (NumeroMascotasAsignadas > 0) NumeroMascotasAsignadas--;
    }

    public string ACadena()
    {
        string disponible = (NumeroMascotasAsignadas < NumeroMaximoMascotas) ? "Sí" : "No";
        
        return $"Cuidador: {Nombre} ({Especialidad})\n" +
               $"  Mascotas asignadas: {NumeroMascotasAsignadas}/{NumeroMaximoMascotas}\n" +
               $"  Disponible para más asignaciones: {disponible}";
    }
}
public class Refugio
{
    public Guid Id { get; }
    public string Nombre { get; }

    private List<Animal> _animales = new();
    private List<Cuidador> _cuidadores = new();
    
    private List<(Animal animal, Cuidador cuidador)> _asignaciones = new();

    public Refugio(string nombre)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
    }

    public void AñadeCuidador(Cuidador c)
    {
        if (!_cuidadores.Contains(c))
            _cuidadores.Add(c);

    }

    public void AñadeAnimal(Animal a)
    {
        if (!_animales.Contains(a))
            _animales.Add(a);
    }

    public void AsignaAnimalACuidador(Animal animal, Cuidador cuidador)
    {
        if (cuidador.AsignaMascotaSiDisponible())
        {
            animal.Asigna();
            _asignaciones.Add((animal, cuidador));
        }
    }

    public string ACadena()
    {
        string sb = $"Refugio: {Nombre}\n";
        sb += $"Total de animales: {_animales.Count}\n";
        sb += $"Total de cuidadores: {_cuidadores.Count}\n";
        sb += $"Total de asignaciones: {_asignaciones.Count}\n";

        sb += "--- Información de animales ---\n";
        foreach (Animal a in _animales)
        {
            int numCuidadores = _asignaciones.Count(t => t.animal == a);
            sb += $"{a.ACadena()}\n";
            sb += $"Número de cuidadores: {numCuidadores}\n";
        }

        sb += "--- Información de cuidadores ---\n";
        foreach (Cuidador c in _cuidadores)
        {
            sb += $"{c.ACadena()}\n";
        }

        sb += "--- Resumen del refugio ---\nDetalle de asignaciones:\n";
        foreach (var t in _asignaciones)
        {
            sb += $"- {t.animal.Nombre} ↔ {t.cuidador.Nombre}\n";
        }

        return sb;
    }
}
public class Program
    {
        public static void GestionRefugio()
        {
            Console.WriteLine("Ejercicio 5: Sistema de refugio con agregación múltiple\n");
            Console.WriteLine("Creando refugio...");
            Refugio refugio = new Refugio("Hogar Feliz");
            Console.WriteLine($"Refugio creado: {refugio.Nombre}\n");

            Console.WriteLine("Registrando cuidadores en el refugio...");
            Cuidador ana = new Cuidador("11111111A", "Ana López", 5, "Veterinaria");
            refugio.AñadeCuidador(ana);
            Console.WriteLine("Cuidador añadido: Ana López (Veterinaria) - Máximo 5 mascotas");
            Cuidador carlos = new Cuidador("22222222B", "Carlos Ruiz", 3, "Entrenador");
            refugio.AñadeCuidador(carlos);
            Console.WriteLine("Cuidador añadido: Carlos Ruiz (Entrenador) - Máximo 3 mascotas");
            Cuidador maria = new Cuidador("33333333C", "María Pérez", 2, "Voluntaria");
            refugio.AñadeCuidador(maria);
            Console.WriteLine("Cuidador añadido: María Pérez (Voluntaria) - Máximo 2 mascotas");

            Console.WriteLine("\nRegistrando animales en el refugio...");
            Animal max = new Animal("Max", "Perro", 3);
            refugio.AñadeAnimal(max);
            Console.WriteLine("Animal añadido: Max (Perro) - Edad: 3 años");
            Animal luna = new Animal("Luna", "Gato", 2);
            refugio.AñadeAnimal(luna);
            Console.WriteLine("Animal añadido: Luna (Gato) - Edad: 2 años");

            Console.WriteLine("\nRealizando asignaciones de cuidadores...");
            Console.WriteLine("Asignando Max a Ana López...");
            Console.WriteLine("  - Verificando disponibilidad de Ana López... " + (ana.NumeroMascotasAsignadas < ana.NumeroMaximoMascotas ? "Disponible" : "No disponible"));
            refugio.AsignaAnimalACuidador(max, ana);
            Console.WriteLine("  - Max ha sido asignado correctamente");

            Console.WriteLine("Asignando Max a Carlos Ruiz...");
            Console.WriteLine("  - Verificando disponibilidad de Carlos Ruiz... " + (carlos.NumeroMascotasAsignadas < carlos.NumeroMaximoMascotas ? "Disponible" : "No disponible"));
            refugio.AsignaAnimalACuidador(max, carlos);
            Console.WriteLine("  - Max ha sido asignado correctamente");

            Console.WriteLine("Asignando Luna a Ana López...");
            Console.WriteLine("  - Verificando disponibilidad de Ana López... " + (ana.NumeroMascotasAsignadas < ana.NumeroMaximoMascotas ? "Disponible" : "No disponible"));
            refugio.AsignaAnimalACuidador(luna, ana);
            Console.WriteLine("  - Luna ha sido asignado correctamente");

            Console.WriteLine("Asignando Luna a María Pérez...");
            Console.WriteLine("  - Verificando disponibilidad de María Pérez... " + (maria.NumeroMascotasAsignadas < maria.NumeroMaximoMascotas ? "Disponible" : "No disponible"));
            refugio.AsignaAnimalACuidador(luna, maria);
            Console.WriteLine("  - Luna ha sido asignado correctamente");

            Console.WriteLine("\nEstado actual del refugio:");
            Console.WriteLine(refugio.ACadena());

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            GestionRefugio();
        }
    }
