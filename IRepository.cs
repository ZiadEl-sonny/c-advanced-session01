using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal interface IRepository<T> // generic interface defines operations that can work with different types
    {
        void Add(T item);
        T Get(int index);
    }
}
