using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsageOfSealedClassAsDerviedClassExample
{
    //if you apply selead keyword to child class it will not throw any error.
    //but if you inherit this child class to one more class that time it will throw compile time error.
    //beacuse selealed keyword is restrict the inheritence process
    internal sealed class  chilld:Parent
    {
        public override void DisplayName()
        {
            Console.WriteLine("I am child class Displayname");
        }
    }
}
