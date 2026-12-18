//Write a simple program to create a generic class with a generic constructor, generic member variable, generic property, and generic method.

using System;
using System.Collections.Generic;
namespace AdvancedFeatures
{
    class GenericClassExample<T>
    {
        private T data; // Generic member variable

        public GenericClassExample(T value)
        {
            data = value;
        }

//Generic property
        public T Data
        {
            get{return data;}
            set{data = value;}
        }

        //Generic method
        public void Display<U>(U message)
        {
            Console.WriteLine("Data: "+ Data);
            Console.WriteLine("Message: "+ message);
        }
    
    public static void Run()
        {
            GenericClassExample<int> obj1 = new GenericClassExample<int>(100); // Creating an object with int type

            obj1.Display<string>("Hello C#!");
            Console.WriteLine();

            GenericClassExample<string> obj2 = new GenericClassExample<string>("Biren"); // Creating an object with string type
            obj2.Display<int>(2026);
        }
    }
    }
