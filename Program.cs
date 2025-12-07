
using System;

public class Circulo
{
    private double radio;
    public Circulo(double radio) { this.radio = radio; }
    public double CalcularArea() { return Math.PI * radio * radio; }
    public double CalcularPerimetro() { return 2 * Math.PI * radio; }
}

public class Rectangulo
{
    private double ancho;
    private double alto;
    public Rectangulo(double ancho, double alto)
    {
        this.ancho = ancho;
        this.alto = alto;
    }
    public double CalcularArea() { return ancho * alto; }
    public double CalcularPerimetro() { return 2 * (ancho + alto); }
}

public class ProgramaPrincipal
{
    public static void Main()
    {
        Circulo c = new Circulo(5);
        Rectangulo r = new Rectangulo(4, 6);

        Console.WriteLine("CÍRCULO");
        Console.WriteLine("Radio: 5");
        Console.WriteLine("Área: " + c.CalcularArea());
        Console.WriteLine("Perímetro: " + c.CalcularPerimetro());

        Console.WriteLine("\nRECTÁNGULO");
        Console.WriteLine("Ancho: 4, Alto: 6");
        Console.WriteLine("Área: " + r.CalcularArea());
        Console.WriteLine("Perímetro: " + r.CalcularPerimetro());
    }
}
