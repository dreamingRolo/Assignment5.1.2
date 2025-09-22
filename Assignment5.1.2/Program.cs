/* Write a program in C# Sharp to create a function to calculate the sum of the
 * individual digits of a given number.
Test Data :
Enter a number: 1234
Expected Output :
The sum of the digits of the number 1234 is : 10
use modulus
*/

class Program
{
    static int SumOfDigits (int startNumber)
    {
        int num = startNumber;
        int runningSum = 0;

        while (num > 0)
        {
            int lastDigit = num % 10;
            runningSum += lastDigit;
            num /= 10;
        }

        return runningSum;
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Please input a number: ");
        int userInput = Convert.ToInt32(Console.ReadLine());

        int result = SumOfDigits(userInput);
        Console.WriteLine($"The sum is: {result}");
    }
}
