internal class Program
{
    static bool KiemTRaNamNhuan(int n)
    {
        if (n % 4 == 0) return true;
        return false;
    }
    private static void Main(string[] args)
    {
      int n=int.Parse(Console.ReadLine());
        if (KiemTRaNamNhuan(n)) Console.WriteLine("True");
        else Console.WriteLine("False");
    }
}