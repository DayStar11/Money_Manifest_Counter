using System.ComponentModel.Design;
using System.Globalization;

int manifestAmount;
int count = 0;
int ACCUM = 0;
string KeepRunning = "y";
string bankAccNumber;

Console.WriteLine("Enter Your Bank Accounts Number:");
bankAccNumber = Console.ReadLine();
    Console.WriteLine("");

Console.WriteLine("How much money would you like to manifest?");
manifestAmount = int.Parse(Console.ReadLine());
    Console.WriteLine("");
CultureInfo saCulture = CultureInfo.GetCultureInfo("en-ZA");

while(count <= 60 && KeepRunning.Equals("y"))
{
    Console.ForegroundColor = ConsoleColor.Green;
    ACCUM = ACCUM + manifestAmount;

    Console.WriteLine("+" + manifestAmount.ToString("C", saCulture));
        Console.WriteLine("");
    Thread.Sleep(150);
    count++;
    if (count >= 60)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("Would you like to continue?");
        Console.WriteLine("If yes, type y");
        Console.WriteLine("If no, type n");
        KeepRunning = Console.ReadLine();
        count = 0;

    }
}
Console.WriteLine("");
Console.WriteLine("Here's how much money you've received in your bank account " + bankAccNumber + ": " + ACCUM.ToString("C", saCulture));

//recursive method
//priming input $
//$10 000

//while (count <= 60 && KeepRunning = "y")