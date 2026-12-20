namespace theoretical_Q
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1 Overloading, Overriding, and Binding
            // a) What is the difference between Method Overloading and Method Overriding?
            // overloading means making more than one method with the same name bt different number of parameters or diffrerent data types
            // overriding means changing the body of the method , when inheriting it and want to have my own implementation 

            //b) What is the difference between Static Binding and Dynamic Binding?
            // static binding : resolved at compile time , faster , happens with overloading , non-virtual methods methods and method hiding ;
            // Dynamic Binding : resolved at runtime , slightly slower happens with virtual , interface and static methods ;


            //Q2 Sealed Classes and Methods

            //a) What is the purpose of the sealed keyword when applied to a class?
            // when i need to save the class as it is , can't be inherited nomore 

            // b) What is the difference between a sealed class and a sealed method?
            // sealed class can't be inherited and sealed method can't be overridden

            //c) Can a sealed method be overridden? Why?
            // No , sealed keyword make it unable to be overridden
        }
    }
}
