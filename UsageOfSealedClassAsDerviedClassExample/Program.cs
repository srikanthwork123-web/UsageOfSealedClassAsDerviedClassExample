using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsageOfSealedClassAsDerviedClassExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //we can create object for child class.
            //don't create selead class as base class.
            //if you create sealead class as base class it will restrict the inheritence process.
            //so don't apply selead class to base class.
            //
            chilld childObj = new chilld();
            childObj.DisplayName();

        }
    }
}
