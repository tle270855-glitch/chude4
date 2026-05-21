internal class Program
{
    static int DemNguyenAm(string s)
    {
        int o = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == 'a' || s[i] == 'o' || s[i] == 'e' || s[i] == 'u' || s[i] == 'i') o++; 
        }
        return o;
    }
    private static void Main(string[] args)
    {
        string s1=Console.ReadLine();    
        Console.WriteLine(DemNguyenAm(s1));
    }
}