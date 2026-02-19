using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsageOfSealedClassAsDerviedClassExample
{
    internal  class Parent
    {
        public virtual void DisplayName()
        {
            Console.WriteLine("I am parent class Displayname");
        }
    }
}
