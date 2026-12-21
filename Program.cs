using System.ComponentModel;

namespace c_advanced_session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //Q1: What is a generic class? Why use generics?
            //- A generic class is a class that works with a determined type when the class is created
            //-Generics let us reuse code with different types.
            #endregion

            #region question4
            //Q4: What is a generic method? Write Swap<T> method.
            //method declares its own type parameter, it can work with different types.
            int first = 5;
            int second = 10;
            GenMethods.Swap(ref first, ref second);
            Console.WriteLine($"First:{first} , Second:{second}");
            #endregion

            #region question5
            //Q5: Write a generic method FindMax<T> that finds maximum value
            int max = GenMethods.FindMax(new int[] { 4, 9, 2 });
            Console.WriteLine($"The Maximum is : {max}");

            #endregion

            #region qustion13
            //Q13: What does the 'default' keyword do in generics?
            //it gives the default value for T: for example, 0 for int and null for a reference type

            //test SafeList<T>
            SafeList<string> names = new SafeList<string>();
            names.Add("Ziad");
            Console.WriteLine(names.Get(0));
            Console.WriteLine(names.Get(5));
            #endregion

            #region question15
            //Q15: What is covariance? Explain the 'out' keyword.
            //It allows a value of a more specific type to be used where a more general type is expected
            //it uses"out" => output values
            #endregion

            #region question16
            //Q16: What is contravariance? Explain the 'in' keyword.
            //It allows a more general type to be used where a more specific type is expected
            // "in"=> input values
            #endregion

            #region question17
            //Q17: What is the difference between covariance and contravariance ?
            //Covariance is for output; contravariance is for input.


            #endregion

            #region question18
            //Q18: How do static members work in generic types?
            //Each constructed generic type has its own static members.
            //"Store<int> and Store<string> " => each have a separate static value
            #endregion

            #region question19
            //Q19: How can you inherit from a generic class?
            //specify the type argument in the base class => "class TextContainer : Container<string>"

            #endregion

            #region question20
            //Q20: Complete Exercise - Create a generic Cache<TKey,
            //TValue > with Add, Get, Remove, Contains, and expiration support.

            Cache<string, string> cache = new Cache<string, string>();
            cache.Add("message", "Hello", TimeSpan.FromMinutes(1));

            if (cache.Get("message", out string value))
            {
                Console.WriteLine(value);
            }
            #endregion
        }
    }
}
