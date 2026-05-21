internal class Program
{
    static int  TinhGiaiThua(int n)
    {
        int kq = 1;
        for (int i = 1; i <= n ; i++) kq *= i; 
        return kq;
    }
    private static void Main(string[] args)
    {
       int n=int.Parse(Console.ReadLine());
        int kq1 = TinhGiaiThua(n);
        Console.WriteLine("giai thua cua n:"+kq1);
    }
}