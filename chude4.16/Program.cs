internal class Program
{
    static void Xoakitutrunglap(string s,ref bool []a)
    {
        for(int i=0;i<s.Length;i++) 
        {
            int x = (int)s[i];
            if (a[x]==true)
            {
                Console.Write(s[i]);
                a[x] = false;
            }    
        }
    }
    private static void Main(string[] args)
    {
        bool[] a = new bool[10001];
        string s = Console.ReadLine();
        for (int i = 0; i < s.Length; i++) { a[(int)s[i]] = true; }
        Xoakitutrunglap(s,ref a);
    }
}