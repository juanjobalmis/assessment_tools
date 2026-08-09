
public record Contacto(string Nombre, string Telefono);

public class Propietario
{
    public string Dni { get; }
    public string Nombre { get; }
    public DateOnly FechaNacimiento { get; }

    public Propietario(string dni, string nombre, DateOnly fechaNacimiento)
    {
        Dni = dni;
        Nombre = nombre;
        FechaNacimiento = fechaNacimiento;
    }

    public string ACadena()
    {
        return $"{Nombre}\nDNI: {Dni}\nFecha de nacimiento: {FechaNacimiento}";
    }
}

public class CompañiaTelefonica
{
    public Guid Id { get; }
    public string Codigo { get; }
    public string Nombre { get; }

    private List<string> _telefonosRegistrados;

    public CompañiaTelefonica(string codigo, string nombre)
    {
        Id = Guid.NewGuid();
        Codigo = codigo;
        Nombre = nombre;
        _telefonosRegistrados = new List<string>();
    }

    public int CantidadTelefonosRegistrados => _telefonosRegistrados.Count;

    public void RegistraTelefono(Telefono telefono)
    {
        _telefonosRegistrados.Add(telefono.Numero);
        Console.WriteLine($"Teléfono registrado en {Nombre}");
    }

    public string ACadena()
    {
        return $"Compañía: {Nombre} ({Codigo})\nTeléfonos registrados: {CantidadTelefonosRegistrados}";
    }
}

public class Telefono
{
    public Guid Id { get; }
    public string Numero { get; }
    public string Marca { get; }
    public string Modelo { get; }
    public DateOnly FechaCompra { get; }
    
    public Propietario Propietario { get; }
    // Referencia
    public CompañiaTelefonica Compañia { get; } 

    private List<Contacto> _contactos;

    public Telefono(string numero, string marca, string modelo, DateOnly fechaCompra, Propietario propietario, CompañiaTelefonica compañia)
    {
        Id = Guid.NewGuid();
        Numero = numero; 
        Marca = marca;
        Modelo = modelo;
        FechaCompra = fechaCompra;
        Propietario = propietario;
        Compañia = compañia;
        _contactos = new List<Contacto>();
    }

    public void AñadeContacto(Contacto contacto)
    {
        _contactos.Add(contacto);
        Console.WriteLine($"Contacto añadido: {contacto.Nombre} - {contacto.Telefono}");
    }

    public string ACadena()
    {
        string listaContactos = "";
        foreach (var c in _contactos)
        {
            listaContactos += $"\n- {c.Nombre}: {c.Telefono}";
        }

        return $"""
        Teléfono ID: {Numero}
        Marca: {Marca}, Modelo: {Modelo}
        Fecha de compra: {FechaCompra:dd/MM/yyyy}
        Propietario: {Propietario.Nombre} (DNI: {Propietario.Dni})
        Compañía: {Compañia.Nombre} ({Compañia.Codigo})
        Contactos almacenados: {_contactos.Count}{listaContactos}
        """;
    }
}

public class Program
{
    public static void GestionTelefono()
    {
        Console.WriteLine("Ejercicio 4: Sistema de gestión de teléfonos\n");

        Console.WriteLine("Creando propietario del teléfono...");
        var propietario = new Propietario("12345678A", "Ana García", new DateOnly(1990, 5, 15));
        Console.WriteLine($"Propietario: {propietario.Nombre}");
        Console.WriteLine($"DNI: {propietario.Dni}");
        Console.WriteLine($"Fecha de nacimiento: {propietario.FechaNacimiento}");

        Console.WriteLine("Creando compañía telefónica...");
        var compañia = new CompañiaTelefonica("ES001", "Movistar");

        Console.WriteLine($"Compañía: {compañia.Nombre}");
        Console.WriteLine($"Código: {compañia.Codigo}");

        Console.WriteLine("Creando teléfono con propietario...");
        
        string numeroAleatorio = "6" + new Random().Next(10000000, 99999999).ToString();
        var telefono = new Telefono(numeroAleatorio, "iPhone", "15 Pro", new DateOnly(2025, 8, 15), propietario, compañia);
        
        Console.WriteLine($"Teléfono ID: {telefono.Id}");
        Console.WriteLine($"Marca: {telefono.Marca}");
        Console.WriteLine($"Modelo: {telefono.Modelo}");
        Console.WriteLine($"Fecha de compra: {telefono.FechaCompra}");
        Console.WriteLine($"Propietario: {telefono.Propietario.Nombre}");
        Console.WriteLine($"Compañía: {telefono.Compañia.Nombre}");

        Console.WriteLine("Añadiendo contactos al teléfono...");
        telefono.AñadeContacto(new Contacto("Luis Pérez", "666111222"));
        telefono.AñadeContacto(new Contacto("María López", "677333444"));
        telefono.AñadeContacto(new Contacto("Pedro Ruiz", "688555666"));

        Console.WriteLine("Registrando teléfono en la compañía...");
        compañia.RegistraTelefono(telefono);
        Console.WriteLine($"Teléfonos registrados en {compañia.Nombre}: {compañia.CantidadTelefonosRegistrados}");

        Console.WriteLine("=== ESTADO FINAL DEL SISTEMA ===");
        
        Console.WriteLine("--- Teléfono ---");
        Console.WriteLine(telefono.ACadena());

        Console.WriteLine("--- Compañía ---");
        Console.WriteLine(compañia.ACadena());
        Console.WriteLine("\n\"Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    static void Main(string[] args)
    {
        GestionTelefono();
    }
}
