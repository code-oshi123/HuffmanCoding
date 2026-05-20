using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuffmanCoding.Helpers
{
    public static class InputValidator
    {
        public static bool IsValidInput(string text)
        {
            return !string.IsNullOrWhiteSpace(text);
        }

        public static bool IsBinary(string bits)
        {
            foreach (char c in bits)
            {
                if (c != '0' && c != '1')
                    return false;
            }

            return true;
        }
    }
}
