using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class IntArray
    {
        public int Count { get; set; }
        public int[] Numbers { get; set; }
        public IntArray(int[] numbers)
        {
            this.Numbers = numbers;
            this.Count = numbers.Length;
        }
        public void SortExchange()
        {
            for (int i = 0; i < Count - 1; i++)
                for (int j = i + 1; j < Count; j++)
                    if (Numbers[i] > Numbers[j])
                    {
                        int t = Numbers[i];
                        Numbers[i] = Numbers[j];
                        Numbers[j] = t;
                    }
        }
        public void SortInsert()
        {
            for (int i = 1; i < Count; i++)
                for (int j = i; j > 0 && Numbers[j - 1] > Numbers[j]; j--)
                {
                    int t = Numbers[j];
                    Numbers[j] = Numbers[j - 1];
                    Numbers[j - 1] = t;
                }
        }
    }
}
