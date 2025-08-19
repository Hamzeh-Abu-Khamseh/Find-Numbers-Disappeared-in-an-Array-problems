using System;


public class Program
{
    public static List<int>DisappearedNumbers(int[] numbers)
    {
        List<int>result = new List<int>();
        HashSet<int> numberSet = new HashSet<int>(numbers);

        for (int i = 1; i <=numbers.Length; i++)
        {
            if (!numberSet.Contains(i))
                result.Add(i);
        }
        return result;
    }
    public static void Main(string[] args)
    {
        int[] numbers = { 4, 3, 2, 7, 8, 2, 3, 1 };
    
        List<int> disappearedNumbers = DisappearedNumbers(numbers);
        Console.WriteLine("Disappeared Numbers: " + string.Join(", ", disappearedNumbers));

        Console.ReadKey();
    }
}