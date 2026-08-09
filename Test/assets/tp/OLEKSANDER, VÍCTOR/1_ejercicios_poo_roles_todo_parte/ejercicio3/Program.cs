
//TODO: Implementa las clases necesarias y la relación entre ellas para resolver el ejercicio
public record class Coordenada
{
	public double Latitud { get; }
	public double Longitud { get; }
	public int Altitud { get; }
	public Coordenada(double latitud, double longitud, int altitud)
	{
		Latitud = Math.Clamp(latitud, -90, 90);
        Longitud = Math.Clamp(longitud, -180, 180);
        Altitud = Math.Max(altitud, 0);
	}
	public double DistanciaA(Coordenada otra)
	{
		const double RADIO_TIERRA_KM = 6371;

        double diferenciaLatitud = GradosARadianes(otra.Latitud - Latitud);
        double diferenciaLongitud = GradosARadianes(otra.Longitud - Longitud);

        double latitud1 = GradosARadianes(Latitud);
        double latitud2 = GradosARadianes(otra.Latitud);

        double a = Math.Sin(diferenciaLatitud / 2) * Math.Sin(diferenciaLatitud / 2) +
                   Math.Sin(diferenciaLongitud / 2) * Math.Sin(diferenciaLongitud / 2) * Math.Cos(latitud1) * Math.Cos(latitud2);
        
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));

        return RADIO_TIERRA_KM * c;
    }

    private double GradosARadianes(double grados) => grados * (Math.PI / 180);
	
	public bool EsHemisferioNorte => Latitud >= 0;
	public bool EsHemisferioEste => Longitud >= 0;
	public Coordenada MueveNorte(double grados)
	{
		return new Coordenada(Latitud + grados, Longitud, Altitud);
	}
	public Coordenada MueveEste(double grados)
	{
		double nuevaLongitud = Longitud + grados;
		while (nuevaLongitud > 180) nuevaLongitud -= 360;
		while (nuevaLongitud < -180) nuevaLongitud += 360;
		return new Coordenada(Latitud, nuevaLongitud, Altitud);
	}
}
public record class PuntoInteres (string Nombre, Coordenada Ubicacion);

public class RutaTuristica
{
	private Guid Id { get; }
	private List<PuntoInteres> _puntos = new();
	public string Nombre { get; private set; }
	public string Descripcion { get; private set; }

	public RutaTuristica(string nombre, string descripcion = "")
    {
        Nombre = nombre;
        Descripcion = descripcion;
    }

	public void AgregaPunto(PuntoInteres punto)
	{
		_puntos.Add(punto);
	}
	public double CalculaDistanciaTotal()
	{
		double distanciaTotal = 0;
		if (_puntos.Count < 2)
			return 0;
		for (int i = 0; i < _puntos.Count - 1; i++)
		{
			PuntoInteres actual = _puntos[i];
			PuntoInteres siguiente = _puntos[i + 1];

			distanciaTotal += actual.Ubicacion.DistanciaA(siguiente.Ubicacion);
		}
		return distanciaTotal;
	}
	public double CalculaAltitudPromedio()
	{
		if (_puntos.Count == 0) 
			return 0;

		double sumaTotal = 0;
		foreach (PuntoInteres punto in _puntos)
			sumaTotal += punto.Ubicacion.Altitud;

		return sumaTotal / _puntos.Count;
	}
	public void MueveNorteRuta(double grados)
	{
		for (int i = 0; i < _puntos.Count; i++)
		{
			Coordenada nuevaUbicacion = _puntos[i].Ubicacion.MueveNorte(grados);
			_puntos[i] = new PuntoInteres(_puntos[i].Nombre, nuevaUbicacion);		
		}
	}
	public bool RutaMasAlEste()
	{
		int countEste = 0;
		foreach (PuntoInteres p in _puntos)
		{
			if (p.Ubicacion.EsHemisferioEste) countEste++;
		}
		return countEste > _puntos.Count / 2;
	}
	public void MuestraRuta()
	{
		Console.WriteLine($"--- Ruta: {Nombre} ---");

		for (int i = 0; i < _puntos.Count; i++)
		{
			PuntoInteres p = _puntos[i];
			Console.WriteLine($"{i + 1}. {p.Nombre} - {p.Ubicacion.Latitud:F4}° N, {p.Ubicacion.Longitud:F4}° E, {p.Ubicacion.Altitud}m");
		}
	}
}

public class Program
{
public static void GestionRutas()
    {
        var cultura = System.Globalization.CultureInfo.InvariantCulture;

        Console.WriteLine("Creando puntos de interés turístico...");
        
        PuntoInteres p1 = new PuntoInteres("Torre Eiffel (París)", new Coordenada(48.8584, 2.2945, 300));
        PuntoInteres p2 = new PuntoInteres("Sagrada Familia (Barcelona)", new Coordenada(41.4036, 2.1744, 170));
        PuntoInteres p3 = new PuntoInteres("Big Ben (Londres)", new Coordenada(51.4994, -0.1245, 96));

        Console.WriteLine($"Punto 1: Torre Eiffel");
        Console.WriteLine($"Coordenadas: {p1.Ubicacion.Latitud.ToString("0.0000", cultura)}° N, {p1.Ubicacion.Longitud.ToString("0.0000", cultura)}° E");
        Console.WriteLine($"Altitud: {p1.Ubicacion.Altitud} metros");

        Console.WriteLine($"Punto 2: Sagrada Familia");
        Console.WriteLine($"Coordenadas: {p2.Ubicacion.Latitud.ToString("0.0000", cultura)}° N, {p2.Ubicacion.Longitud.ToString("0.0000", cultura)}° E");
        Console.WriteLine($"Altitud: {p2.Ubicacion.Altitud} metros");

        Console.WriteLine($"Punto 3: Big Ben");
        Console.WriteLine($"Coordenadas: {p3.Ubicacion.Latitud.ToString("0.0000", cultura)}° N, {p3.Ubicacion.Longitud.ToString("0.0000", cultura)}° E");
        Console.WriteLine($"Altitud: {p3.Ubicacion.Altitud} metros");

        Console.WriteLine("Calculando distancias entre puntos...");
        Console.WriteLine($"Distancia entre Torre Eiffel y Sagrada Familia: {p1.Ubicacion.DistanciaA(p2.Ubicacion).ToString("F2", cultura)} km");
        Console.WriteLine($"Distancia entre Torre Eiffel y Big Ben: {p1.Ubicacion.DistanciaA(p3.Ubicacion).ToString("F2", cultura)} km");
        Console.WriteLine($"Distancia entre Sagrada Familia y Big Ben: {p2.Ubicacion.DistanciaA(p3.Ubicacion).ToString("F2", cultura)} km");

        Console.WriteLine("--- Verificación de hemisferios ---");
        Console.WriteLine($"Torre Eiffel: Hemisferio Norte ({p1.Ubicacion.EsHemisferioNorte.ToString().ToLower()}), Hemisferio Este ({p1.Ubicacion.EsHemisferioEste.ToString().ToLower()})");
        Console.WriteLine($"Sagrada Familia: Hemisferio Norte ({p2.Ubicacion.EsHemisferioNorte.ToString().ToLower()}), Hemisferio Este ({p2.Ubicacion.EsHemisferioEste.ToString().ToLower()})");
        Console.WriteLine($"Big Ben: Hemisferio Norte ({p3.Ubicacion.EsHemisferioNorte.ToString().ToLower()}), Hemisferio Este ({p3.Ubicacion.EsHemisferioEste.ToString().ToLower()})");

        Console.WriteLine("--- Movimiento individual de coordenadas ---");
        
        Coordenada p1Movido = p1.Ubicacion.MueveNorte(0.01);
        Console.WriteLine($"Torre Eiffel movida 0.01° al Norte: {p1Movido.Latitud.ToString("0.0000", cultura)}° N, {p1Movido.Longitud.ToString("0.0000", cultura)}° E, {p1Movido.Altitud}m");

        Coordenada p2Movido = p2.Ubicacion.MueveEste(0.05);
        Console.WriteLine($"Sagrada Familia movida 0.05° al Este: {p2Movido.Latitud.ToString("0.0000", cultura)}° N, {p2Movido.Longitud.ToString("0.0000", cultura)}° E, {p2Movido.Altitud}m");

        Console.WriteLine("Creando ruta Europa Occidental...");
        RutaTuristica ruta = new RutaTuristica("Europa Occidental", "Capitales");

        Console.WriteLine("Agregando Torre Eiffel a la ruta...");
        ruta.AgregaPunto(p1);
        Console.WriteLine("Agregando Sagrada Familia a la ruta...");
        ruta.AgregaPunto(p2);
        Console.WriteLine("Agregando Big Ben a la ruta...");
        ruta.AgregaPunto(p3);

        Console.WriteLine("--- Estado inicial de la ruta ---");
        ruta.MuestraRuta();

        Console.WriteLine("--- Cálculos generales ---");
        Console.WriteLine($"Distancia total de la ruta: {ruta.CalculaDistanciaTotal().ToString("F2", cultura)} km");
        Console.WriteLine($"Altitud promedio de la ruta: {ruta.CalculaAltitudPromedio().ToString("F2", cultura)} metros");

        bool masEste = ruta.RutaMasAlEste();
        Console.WriteLine($"¿La ruta tiene más puntos al Este? {masEste.ToString().ToLower()} (2 puntos en hemisferio Este vs 1 en Oeste)");

        Console.WriteLine("--- Moviendo toda la ruta 0.1° al Norte ---");
        Console.WriteLine("Aplicando movimiento a todos los puntos...");
        ruta.MueveNorteRuta(0.1);

        Console.WriteLine("--- Estado después del movimiento ---");
        ruta.MuestraRuta();

        Console.WriteLine("--- Nuevos cálculos tras el movimiento ---");
        Console.WriteLine($"Nueva distancia total: {ruta.CalculaDistanciaTotal().ToString("F2", cultura)} km");
        Console.WriteLine($"Nueva altitud promedio: {ruta.CalculaAltitudPromedio().ToString("F2", cultura)} metros (sin cambios)");
        Console.WriteLine($"¿La ruta modificada sigue teniendo más puntos al Este? {ruta.RutaMasAlEste().ToString().ToLower()}");
    }
	static void Main(string[] args)
	{
		Console.WriteLine("Ejercicio 3: Sistema de coordenadas con records\n");
		//TODO: Implementar la lógica de gestión de coordenadas
		
		GestionRutas();
		
		Console.WriteLine("Presiona cualquier tecla para salir...");
		Console.ReadKey();
	}
}
