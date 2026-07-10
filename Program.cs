using System;



public class PalindromeChecker
{
    public static void IsPalindrome()
    {
        Console.WriteLine("Write a word, Let me help you to check if it is palindrome!");
        string s = Convert.ToString(Console.ReadLine()!);

        while (s == "")
        {
            Console.WriteLine("Dont Leave It Empty Write A word To help you Check!!");
            s = Convert.ToString(Console.ReadLine()!);
        }
        string conv = "";
        for (int i = s.Length-1; i >=0; i-- )
        {
            conv += s[i];
        }
        if (conv == s)
        {
           Console.WriteLine("Your Input Is a Palindrome"); 
        }
        else
        {
            Console.WriteLine("Your Input Is Not A Palindrome");
        }
    } 
}


class Program()
{
    static void Main()
    {
        PalindromeChecker.IsPalindrome();
    }
}
