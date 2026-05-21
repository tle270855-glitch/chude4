internal class Program
{
    static int fibo(int x1)
    {
        if(x1==0) return 0;
        if(x1== 1) return 1;
        return fibo(x1 - 1) + fibo(x1 - 2);
    }
    static void InFibonacci(int x)
    {
        for(int i=0;i<x;i++)
        {
           Console.WriteLine(fibo(i));
        }    
    }
    private static void Main(string[] args)
    {
        int n=int.Parse(Console.ReadLine());
        InFibonacci(n);
    }
}