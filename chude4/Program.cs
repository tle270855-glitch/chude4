internal class Program
{
    static int Tinhtong(int a,int b)
    {
        return a + b;
    }
    private static void Main(string[] args)
    {
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        int c=Tinhtong(a,b);
        Console.WriteLine(c);
    }
}