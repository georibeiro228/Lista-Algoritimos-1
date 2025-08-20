public class Program
{
    public static void Main(string[] args)
    {
        double numero1, numero2,numero3, soma, media;

        Console.WriteLine("Digite o valor 1: ");
        numero1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o valor 2: ");
        numero2 = double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o valor 3: ");
        numero3 = double.Parse(Console.ReadLine());
        
        soma=numero1 + numero2+numero3;
        media = soma / 3;

        Console.WriteLine("A media aritmetica é : " + media);
    }
}