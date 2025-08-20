using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    public static void Main(string[] args)
{
        double numero, dobro, triplo, raizquad;
        Console.WriteLine("Digite um numero: ");
        numero= double.Parse(Console.ReadLine());

        dobro = numero * 2;
        triplo = numero * 3;
        raizquad = numero * numero;

        Console.WriteLine("o dobro é: " + dobro);
        Console.WriteLine("o triplo é: "+ triplo);
        Console.WriteLine("a raiz quadrada é: "+raizquad);

    }
}
