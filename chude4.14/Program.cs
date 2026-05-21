internal class Program
{
    static int Tinhtongcacchuso(string n)
    {
        int tong = 0;
        for(int i=0;i<n.Length; i++) 
        {
            int so = n[i] - '0';
            tong += so;
        }
        return tong;
    }
    private static void Main(string[] args)
    {
       string n=Console.ReadLine();
       Console.WriteLine("tinh tong cac chu so:"+Tinhtongcacchuso(n));
    }
}