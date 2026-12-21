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
            int first = 5;
            int second = 10;
            GenMethods.Swap(ref first, ref second);
            Console.WriteLine($"First:{first} , Second:{second}");
            #endregion
        }
    }
}
