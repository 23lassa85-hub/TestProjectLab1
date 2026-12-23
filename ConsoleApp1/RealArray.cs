using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class RealArray
    {
        public int Count { get; set; }
        public double[] Numbers { get; set; }
        public RealArray(double[] numbers)
        {
            this.Numbers = numbers;
            this.Count = numbers.Length;
        }
        public double Average()
        {
            double sum = 0;
            for (int i = 0; i < Count; i++)
                sum += Numbers[i];
            return sum / Count;
        }
        public double Max()
        {
            double max = Numbers[0];
            for (int i = 1; i < Count; i++)
                if (Numbers[i] > max)
                    max = Numbers[i];
            return max;
        }
        public double Min()
        {
            double min = Numbers[0];
            for (int i = 1; i < Count; i++)
                if (Numbers[i] < min)
                    min = Numbers[i];
            return min;
        }
    }
}
