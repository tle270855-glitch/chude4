internal class Program
{
    static double Tinhtrungbinh(int[]arr)
    {
        double kq = 0;
        for (int i = 0; i < arr.Length; i++) kq += arr[i];
        return kq / arr.Length;
        
    }
    private static void Main(string[] args)
    {
        string s=Console.ReadLine();
        string[] parts = s.Split(',');
        int[] arr = new int[parts.Length];
        for(int i=0;i<parts.Length;i++)
        {
            arr[i] = int.Parse(parts[i]);
        }    
        Console.WriteLine(Tinhtrungbinh(arr));
    }
}