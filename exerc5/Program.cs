using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class Program
{
    public static void Main(string[] args)
{
     double valorhora, numerohoras, salariodomes;

       Console.WriteLine("Digite o valor da hora de trabalho:");
       valorhora = double.Parse(Console.ReadLine());

       Console.WriteLine("Digite o numero de horas trabalhadas:");
       numerohoras = double.Parse(Console.ReadLine());

        salariodomes = valorhora * numerohoras;

        Console.WriteLine("O salário do mês é: R$"+salariodomes);
}
}
