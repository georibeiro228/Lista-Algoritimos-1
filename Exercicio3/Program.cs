public class Program
{
    public static void Main(string[] args)
{
        double celsius, fahrenheit;
        Console.WriteLine("Digite a temperatura em celsius: ");
        celsius= double.Parse(Console.ReadLine());

        fahrenheit = celsius * 1.8 + 32;

        Console.WriteLine("O valor da temperatura em graus fahrenheit  é: " + fahrenheit);

}

}
