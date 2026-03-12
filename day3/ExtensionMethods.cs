using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommonFunctions;
namespace day3
{
    internal class ExtensionMethods
    {
        static void Main()
        {
            NumericFunctions numeric = new  NumericFunctions();
            Console.WriteLine(numeric.Add(1,2,3));
            Console.WriteLine(numeric.IsPrime(2));
            string name = "abc";
            Console.WriteLine(name.ToLower());
            Console.WriteLine(name.ToUpper());
            Console.WriteLine(name.Length);
            Console.WriteLine(name.IsPalindrome());
        }
    }

    static class ExtensionToStringClass
    {
        public static bool IsPalindrome(this string str)
        {
            // my logic goes here
            return true;
        }

        public static bool IsPrime(this NumericFunctions num, int num2)
        {
            // logic comes here
            return true;
        }
    }



}
