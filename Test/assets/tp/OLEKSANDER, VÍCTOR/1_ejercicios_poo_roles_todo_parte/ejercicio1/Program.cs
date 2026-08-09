//TODO: Implementa las clases necesarias y la relación entre ellas para resolver el ejercicio

public class Motor
{
	public int Potencia { get; private set; }
	public bool Encendido { get; private set; }
	public Motor(int potencia)
	{
		Potencia = potencia;
	}
	public void Enciende()
	{
		Encendido = true;
	}

	public void Apaga()
	{
		Encendido = false;
	}
	public bool EstaEncendido()
	{
		return Encendido;
	}
	public string ACadena()
	{
		return $"""
		Motor: {Potencia} CV - Estado: {Encendido}
		""";
	}

}
public class Vehiculo
{
	public string Marca { get; private set; }
	public string Modelo { get; private set; }
	private Motor motor;
	public Motor Motor 
    { 
        get { return motor; } 
    }
	public Vehiculo(string marca, string modelo, int potencia)
	{
		Marca = marca;
		Modelo = modelo;
		motor = new Motor(potencia);	
	}
	public void Arranca()
	{
		Console.WriteLine("Arrancando el vehículo...");
		motor.Enciende();
	}

	public string ACadena()
	{
		return $"""
		Vehículo: {Marca} {Modelo}
		""";
	}

}
public class Program
{
	public static void GestionVehiculo()
	{
		Console.WriteLine("Ejercicio 1: Composición Vehículo-Motor\n");
		//TODO: Implementar la lógica de gestión de vehículos y motores
		
		Vehiculo v = new Vehiculo("Toyota", "Corolla", 120);
		Console.WriteLine(v.ACadena());
		v.Arranca();
		Console.WriteLine(v.ACadena());
		Console.WriteLine("\nPresiona cualquier tecla para salir...");
		Console.ReadKey();
	}

	static void Main(string[] args)
	{
		GestionVehiculo();
	}
}
