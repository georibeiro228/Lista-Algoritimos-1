using System.Data;
using System.Formats.Asn1;

public class Program
{
    public static void Main(string[] args)
{
    double numero1, numero2, area;

    Console.WriteLine("Digite uma base: ");
    numero1 = double.Parse(Console.ReadLine());

    Console.WriteLine("Digite uma altura: ");
    numero2 = double.Parse(Console.ReadLine());

    area = numero1 * numero2;

    Console.WriteLine("A area do retangulo é: " + area);

}
}

