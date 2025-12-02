using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEssential
{
    internal static class StringHelper
    {
        public static string ToUpperCase(this string input, bool shouldTrim)
        {
            if (shouldTrim)
            {
                input = input.Trim();
            }
            return input.ToUpper();
        }
        public static string Reverse(string input)
        {
            return new string(input.Reverse().ToArray());
        }

    }
}
