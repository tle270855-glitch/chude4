internal class Program
{
    static bool Kiemtranguyento(int n)
    {
        for(int i=2;i<=Math.Sqrt(n);i++)
        {
            if (n % i == 0) return false;
        }
        return true;
    }
    private static void Main(string[] args)
    {
        int x=int.Parse(Console.ReadLine());
        if(Kiemtranguyento(x))Console.WriteLine("True");
        else Console.WriteLine("False");
    }
}