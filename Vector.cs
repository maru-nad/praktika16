using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp37
{
    internal class Vector
    {
        public double[] Values { get; set; }

        public Vector(params double[] values)
        {
            Values = values;
        }
        public double this[int index]
        {
            get
            {
                if (index >= 0 && index < Values.Length)
                {
                    return Values[index];
                }
                throw new IndexOutOfRangeException("Индекс вне диапазона.");
            }
            set
            {
                if (index >= 0 && index < Values.Length)
                {
                    Values[index] = value;
                }
                else
                {
                    throw new IndexOutOfRangeException("Индекс вне диапазона.");
                }
            }
        }
        public static double operator *(Vector v1, Vector v2)
        {
            if (v1.Values.Length != v2.Values.Length)
            {
                throw new ArgumentException("Векторы должны быть одинаковой размерности для скалярного произведения.");
            }

            double result = 0;
            for (int i = 0; i < v1.Values.Length; i++)
            {
                result += v1.Values[i] * v2.Values[i];
            }
            return result;
        }
        public override string ToString()
        {
            return $"[{string.Join(", ", Values)}]";
        }
    }
}
