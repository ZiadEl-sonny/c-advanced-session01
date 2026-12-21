using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class GenMethods
    {
        public static void Swap<T>(ref T first, ref T second)
        {
            T temp = first;
            first = second;
            second = temp;
        }
        public static T FindMax<T>(T[] values) where T : IComparable<T>
        {
            if (values == null || values.Length == 0)
            {
                throw new ArgumentException("Array cannot be empty.");
            }

            T max = values[0];

            for (int i = 1; i < values.Length; i++)
            {
                if (values[i].CompareTo(max) > 0)
                {
                    max = values[i];
                }
            }

            return max;
        }

    }
}
