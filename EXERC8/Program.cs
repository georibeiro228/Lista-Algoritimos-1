using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    public static void Main (string[] args)
    {
        double num1, num2, divreal;
        int divint;

        Console.WriteLine("Digite o pirimeiro numero inteiro");
        num1=double.Parse(Console.ReadLine());

        Console.WriteLine("Digite o segundo numero inteiro");
        num2 = double.Parse(Console.ReadLine());

        divint = (int) (num1 / num2);

        divreal = num1 / num2;

        Console.WriteLine("O resultado da divisão inteira é: "+ divint);
        Console.WriteLine("O resultado da divisão real é: "+ divreal);
    }
}
