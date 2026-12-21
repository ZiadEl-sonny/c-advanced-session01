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
    }
}
