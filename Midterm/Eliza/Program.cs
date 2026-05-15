using System;

namespace Eliza
{
    class Program
    {
        static void Main(string[] args)
        {
            string statement = Console.ReadLine();
            statement = statement.ToLower();
            Console.WriteLine(CreateElizaResponse(statement));
            string statement2 = Console.ReadLine();
            statement2 = statement2.ToLower();
            Console.WriteLine(CreateElizaResponse(statement2));
            string statement3 = Console.ReadLine();
            statement3 = statement3.ToLower();
            Console.WriteLine(CreateElizaResponse(statement3));
            
        }

        static string CreateElizaResponse(string statement)
        {
            if (statement.Contains("my"))
            {
                string[] words = statement.Split(' '); 
                int index = Array.IndexOf(words, "my");
                string plusOne = words[index + 1];
                if (statement.Contains("love") || (statement.Contains("hate")))
                {
                    return "Why do you have such strong feelings for your " + plusOne;
                }
                return "tell me more about your " + plusOne ;
            } 
            if (statement.Contains("love") || (statement.Contains("hate")))
            {
                return "you have strong feelings for that!";
            }
            return "Continue";
        }
    }
}
