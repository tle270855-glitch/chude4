internal class Program
{
    static double luythua(int x1,int y1)
    {
        double r = 1.0;
        for (int i = 1; i <= y1; i++) { r*=x1; }
        return r;
    }
    private static void Main(string[] args)
    {
       int x=int.Parse(Console.ReadLine());
       int y=int.Parse(Console.ReadLine());
        Console.WriteLine(luythua(x,y));
    }
}