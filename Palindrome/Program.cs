using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Palindrome
{
    class Program
    {
        static void Main(string[] args)
        {
            
            string s = "Madam, I'm Adam ";
            string s2 = "Sir, I'm Jerry ";
            s = s.ToLower();
            s = s.Replace(" ", "");
            s = Regex.Replace(s, @"[^\w\d\s]", "");
            Console.WriteLine(s + IsPalindrome(s));
            Console.WriteLine(s2 + IsPalindrome(s2));
        }

        public static bool IsPalindrome(string s)
        {
            Queue<char> FIFO = new Queue<char>(s.ToCharArray());
            Stack<char> LIFO = new Stack<char>(s.ToCharArray());
            if (string.IsNullOrEmpty(s) || s.Length == 1)
            {
                return true;
            }
            while (FIFO.Count > 0 && LIFO.Count > 0)
            {
                if (FIFO.Peek() != LIFO.Peek())
                {
                    return false;
                }
                FIFO.Dequeue();
                LIFO.Pop();
                if (LIFO.Count == 0 && FIFO.Count == 0)
                {
                    return true; 
                }
            }
            return false;
        }
    }
}
