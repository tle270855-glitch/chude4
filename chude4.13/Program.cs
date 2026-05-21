internal class Program
{
    static int TimMin(int[] arr)
    {
       int o = 1000000;
        for(int i=0;i<arr.Length;i++) 
        {
            if (arr[i] < o) o = arr[i];
        }
        return o;
    }
    private static void Main(string[] args)
    {
        string s = Console.ReadLine();
        string[] s1 = s.Split(',');
        int[]arr=new int[s1.Length]; 
        for(int i=0;i<s1.Length;i++) { arr[i] = int.Parse(s1[i]); }
        Console.WriteLine(TimMin(arr));

    }
}