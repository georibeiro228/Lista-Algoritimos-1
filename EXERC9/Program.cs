public class Program
{
    public static void Main(string[] args)
 {
        int valor1, valor2, minha;
        Console.WriteLine("Digite o priemiro valor: ");
        valor1=int.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo valor: ");
        valor2 = int.Parse(Console.ReadLine());

        minha = valor1;
        valor1=valor2;
        valor2 = minha;

        Console.WriteLine(" O resultado da troca valor 1 é: " + valor1);
        Console.WriteLine(" O resultado da troca valor 2 é: " + valor2 );
    }
}