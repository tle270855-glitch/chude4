internal class Program
{
    static void Sapxepmang(int[]arr)
    {
        for (int i = 0; i <= arr.Length-2;i++)
        {
            for(int j=i+1;j<=arr.Length-1;j++)
            {
                if (arr[j] < arr[i])
                {
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }   
            }    
        }    
        for(int i = 0; i < arr.Length; i++) Console.WriteLine(arr[i]);
    }
    private static void Main(string[] args)
    {
        string s = Console.ReadLine();
        string[] s1 = s.Split(',');
        int[]arr=new int[s1.Length];
        for(int i = 0; i < s1.Length; i++) arr[i] = int.Parse(s1[i]);
        Sapxepmang(arr);
    }
}