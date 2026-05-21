internal class Program
{
    static double CelsiusToFahrenheit(double c)
    {
        return (c * 1.8) + 32;
    }
    private static void Main(string[] args)
    {
        double n = double.Parse(Console.ReadLine());
        Console.WriteLine(CelsiusToFahrenheit(n));
    }
}