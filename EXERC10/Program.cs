using System.Drawing;

public class Program
{
    public static void Main (string[] args)
{
        double valorproduto, percentualdesconto, valordesconto, valorfinal;

        Console.WriteLine("Digite o valor do produto: R$ : ");
        valorproduto=double.Parse(Console.ReadLine());
        Console.WriteLine("Digite o percentual de desconto: %  ");
        percentualdesconto = double.Parse(Console.ReadLine());

        valordesconto = valorproduto * (percentualdesconto / 100);
        valorfinal = valorproduto - valordesconto;

        Console.WriteLine("O valor do desconto é: R$ " + valordesconto);
        Console.WriteLine(" O valor final com descontos: R$ " + valorfinal);

    }
}
