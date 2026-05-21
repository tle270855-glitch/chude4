internal class Program
{
    static int Demsotu(string s)
    {
        int kq = 1;
        for(int i=0;i<s.Length;i++)
        {
            if (s[i] == ' ') kq++;
        }
        return kq;
    }
    private static void Main(string[] args)
    {
        string s = Console.ReadLine();
        Console.WriteLine(Demsotu(s));

    }
}