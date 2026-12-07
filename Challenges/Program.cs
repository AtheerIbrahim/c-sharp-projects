using System;
namespace Challenges
{
    public class Program
    {
        public static void StringNumberProcessor(string p1, string p2, string p3, string p4)
        {
            string[] list = {p1,p2,p3,p4};
            string text = "";
            int sum = 0;
            foreach (string item in list)
            {
                if (int.TryParse(item, out int number))
                {
                    sum += number;
                }
                else
                {
                    text += " " + item;
                }
            }
            Console.Write($"{text} ; {sum}");
        }
        public static void SwapObjects(ref dynamic p1, ref dynamic p2)
        {
            dynamic temp;
            if (p1.GetType() == p2.GetType())
            {
                if (p1 is int && p2 is int)
                {
                    if (p1 > 18 && p2 > 18)
                    {
                        temp = p1;
                        p1 = p2;
                        p2 = temp;
                    }
                    else
                    {
                        Console.WriteLine("Error: Value must be more than 18");
                    }
                }
                else if (p1 is string && p2 is string)
                {
                    if (p1.Length > 5 && p2.Length > 5)
                    {
                        temp = p1;
                        p1 = p2;
                        p2 = temp;
                    }
                    else
                    {
                        Console.WriteLine("Error: Length must be more than 5");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Unsupported type!");
                }
            }
            else
            {
                Console.WriteLine("Error: Objects must be of same types");
            }
        }
        public static void GuessingGame()
        {
            Random random = new Random();
            int r = random.Next(1,99);
            while (true)
            {
                Console.WriteLine($"Guess a number");
                int num = Convert.ToInt16(Console.ReadLine());
                if (r == num)
                {
                    Console.WriteLine("Well done, game ended.");
                    break;
                }
            }
        }
        public static void ReverseWords(string text)
        {
            string[] t = text.Split(" ");
            foreach (var item in t)
            {
                char[] CharArray = item.ToCharArray();
                Array.Reverse(CharArray);
                string reversed = new string (CharArray);
                Console.Write(CharArray);
                Console.Write(" ");
            }
        }
        public static void Main(string[] args)
        {
            // ch1
            StringNumberProcessor("100","Hello","World","400");
            
            //ch2
            object x = true, y = false;
            object num1 = 25, num2 = 30, num3 = 10;
            object str1 = "HelloWorld", str2 = "Programming", str3 = "Hi";
            SwapObjects(ref x,ref y);
            SwapObjects(ref x,ref num1);
            SwapObjects(ref num1,ref num2);
            SwapObjects(ref num3,ref num2);
            SwapObjects(ref str1,ref str2);
            SwapObjects(ref str3,ref str2);
            Console.WriteLine($"num1 = {num1} and num2 = {num2}");
            Console.WriteLine($"str1 = {str1} and str2 = {str2}");

            //ch3
            GuessingGame();

            //ch4
            ReverseWords("This is the original sentence!");
        }
    }
}