using System;
namespace OOP
{
 public class BaseKeyword1
    {
        public static void Run()
        {
            ChildClass child = new ChildClass();
        }
               public class ParentClass
    {
        public int x =10;
        public ParentClass()
        {
            Console.WriteLine("Parent constructor");
        }
        public void print()
        {
            Console.WriteLine("Parent Class");
        }
    }

    public class ChildClass : ParentClass
    {
        public ChildClass() : base()
        {
            Console.WriteLine("Child Constructor");
            base.print();
            Console.WriteLine(base.x);
        }
    }
        }
    }
