internal class Program
{
    static bool Kiemtrachan(int a)
    {
        if (a %2== 0) return true;
        return false;
    }
    private static void Main(string[] args)
    {
        int a=int.Parse(Console.ReadLine());
        if (Kiemtrachan(a)) Console.WriteLine("chan");
        else Console.WriteLine("Le");
    }
}