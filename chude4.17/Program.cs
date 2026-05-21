internal class Program
{
    static int UCLN(int a,int b)
    {
        a=Math.Abs(a); b=Math.Abs(b);
        while(b!=0)
        {
            int t = a % b;
            a = b;
            b=t;
        }
        return a;
    }
    private static void Main(string[] args)
    {
        int a=int.Parse(Console.ReadLine());
        int b=int.Parse(Console.ReadLine());
        Console.WriteLine(UCLN(a,b));
    }
}