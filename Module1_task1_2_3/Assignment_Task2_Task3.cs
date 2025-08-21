
using System.Net.Http.Headers;

public class Assignment
{
    public static void Main(string[] args)
    {
        // Task2
        // Declare an integer array of size 5. Take input from the Console Window using loop. 

        int[] number = new int[5];

        for(int i = 0; i < number.Length; i++)
        {
            Console.Write($"Enter index {i} = ");
            number[i] = Convert.ToInt32(Console.ReadLine());
        }

        // Task3
        //Declare an integer array of size 3. Insert 3 random numbers.

       
        int[] randomNumber = new int[3];

        Random random = new Random();

        for ( int i = 0; i < randomNumber.Length; i++)
        {
            randomNumber[i] = random.Next(0, 101);
        }

        // a) Find the largest number using conditional statement (if-else)

        int largeNumber = randomNumber[0];

        for(int i = 0; i < randomNumber.Length; i++)
        {
            if(largeNumber < randomNumber[i])
            {
                largeNumber = randomNumber[i];
            }
        }
        Console.WriteLine($"Largest Number is = {largeNumber}");

        // b) Find the smallest number using ‘Switch’ statement

        int smallNumber = randomNumber[0];

        switch (smallNumber)
        {
            case int small when small > randomNumber[1]:
                smallNumber = randomNumber[1];
                break;
            case int small when small > randomNumber[2]:
                smallNumber = randomNumber[2];
                break;
            default:
                Console.WriteLine("No value find");
                break;
            
        }

        Console.WriteLine($"Smallest Number is = {smallNumber}");

    }
}