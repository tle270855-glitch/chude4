internal class Program
{
    static string nguoc(string x)
    {
        char[]a= x.ToCharArray();
        Array.Reverse(a);
        return new string (a);
    }    
    static bool Kiemtradoixung(string x)
    {
        if (nguoc(x) == x) return true;
        else return false;
    }
    private static void Main(string[] args)
    {
        string s = Console.ReadLine();
        if (Kiemtradoixung(s) == true) { Console.WriteLine("True"); }
        else Console.WriteLine("False");
    }
}