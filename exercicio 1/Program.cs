public class Program
{
    public static void Main (string[] args)
    {
        int numero1, numero2, soma;
        Console.WriteLine("Digite o vaor 1: ");
        numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o valor 2: ");
        numero2= int.Parse(Console.ReadLine());

        soma= numero1 + numero2;

        Console.WriteLine("O valor da soma é " + soma);
    }
}
