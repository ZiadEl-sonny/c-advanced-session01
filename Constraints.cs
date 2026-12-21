using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    public class Person
    {
    }
    internal class Constraints
    {
        // Q7: What is the 'struct' constraint? Write an example
        //requires a non-nullable value type.
        public static void UseStruct<T>() where T : struct
        {
        }

        // Q8: What is the 'class' constraint? Write an example.
        //requires a reference type.
        public static void UseClass<T>() where T : class
        {
        }

        // Q9: What is the 'new()' constraint? Write an example.
        //requires a public parameterless constructor
        public static T Create<T>() where T : new()
        {
            return new T();
        }

        // Q10:  What is the interface constraint? Write an example.
        //requires the type to implement IDisposable
        public static void DisposeItem<T>(T item) where T : IDisposable
        {
            item.Dispose();
        }

        // Q11: What is the base class constraint? Write an example.
        //requires the type to be Person or derive from it
        public static void UsePerson<T>() where T : Person
        {
        }

        //  How do you apply multiple constraints? Write an example.
        //The order is: class or struct constraint, base class or interfaces, then new().

        public static T CreateComparable<T>()
            where T : class, IComparable<T>, new()
        {
            return new T();
        }
    }
}
