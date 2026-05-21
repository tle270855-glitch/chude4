internal class Program
{
    static int TimMax(int a,int b,int c)
    {
        int d=Math.Max(a,Math.Max(b,c));
        return d;
    }
    private static void Main(string[] args)
    {
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());    
        int c=int.Parse(Console.ReadLine());
        int e=TimMax(a,b,c);
        Console.WriteLine("so lon nhat la:" + e);
    }
}