internal class Program
{
    static string DecimalToBinary(int n)
    {
        if (n == 0) return "0";
        string b = "";
        while(n>0)
        {
            b = (n % 2) + b;
            n = n / 2;
        }
        return b;
    }
    private static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(DecimalToBinary(n));
    }
}