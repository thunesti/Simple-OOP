using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace _321A
{
    internal class CharCounter
    {
        private int range = 250;
        public int[] counts;

        public CharCounter()
        {
            counts = new int[range];
        }

        public void AddText(string text)
        {
            if (!string.IsNullOrWhiteSpace(text))
            {
                foreach (char c in text)
                {
                    counts[(int)c]++;
                }
            }
        }

        public void ShowCounts()
        {
            for (int i = 0; i < range; i++)
            {
                if (counts[i] > 0)
                {
                    char character = (char)i;
                    Console.WriteLine(character + " - " + counts[i]);
                }
            }
        }
    }
}
