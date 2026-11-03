using System;

namespace OOP
{
    public abstract class Employee
{
   public virtual void LeaderName()
        {
            Console.WriteLine("Department leader not assigned.");

        }   
}

public class HRDepartment : Employee
    {
        public override void LeaderName()
        {
            Console.WriteLine("HR Department Leader: Mr. Biren");
            // base.LeaderName();
        }
    }

    public class ITDepartment : Employee
    {
        public override void LeaderName()
        {
            // base.LeaderName();
            Console.WriteLine("IT Department Leader: Mr. Sammu");
        }
    }

    public class FinanceDepartment : Employee
    {
        public override void LeaderName()
        {
            // base.LeaderName();
            Console.WriteLine("Finance Department Leader: Mr. Dicks");
        }
    }

    class MethodOverridingExample
    {
        public static void Run()
        {
            Employee object1 = new HRDepartment();
            Employee object2 = new ITDepartment();
            Employee object3 = new FinanceDepartment();

            object1.LeaderName();
            object2.LeaderName();
            object3.LeaderName();
        }
    }
}