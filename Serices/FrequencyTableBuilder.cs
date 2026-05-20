using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuffmanCoding.Serices
{
    public static class FrequencyTableBuilder
    {
        public static Dictionary<char, int>
            Build(string input)
        {
            Dictionary<char, int> frequency =
                new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (frequency.ContainsKey(c))
                    frequency[c]++;
                else
                    frequency[c] = 1;
            }

            return frequency;
        }
    }
}
