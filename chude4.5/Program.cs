internal class Program
{
   static string DaoNguocChuoi(string x)
    {
        char[]y=x.ToCharArray();
        Array.Reverse(y);
        return new string(y);
    }
    private static void Main(string[] args)
    {
        string s=Console.ReadLine();
        string kq=DaoNguocChuoi(s);
        Console.WriteLine(kq);
    }
}