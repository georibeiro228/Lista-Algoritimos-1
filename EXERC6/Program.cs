public class Program
{
    public static void Main(string[] args)
    {
    int numero, antecessor, sucessor;
        Console.WriteLine("Digite o numero inteiro: ");
        numero= int.Parse(Console.ReadLine());

        antecessor = numero - 1;
        sucessor = numero + 1;

        Console.WriteLine("O numero antecessor é:  " + antecessor);
        Console.WriteLine("O numero sucessor é:" + sucessor);



 }
}
