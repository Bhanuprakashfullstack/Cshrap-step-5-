using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_A
{
    class ClassC
    {
        void DisplayclassC()
        {
            //Console.WriteLine($"Private Access modifer{privateAccessmodifer}")//we cannot access a private class to any child classes

            ////Console.WriteLine($"Private Access modifer{privateAccessmodifer}");//we cannot access a private class to any child classes
            //Console.WriteLine(proctectedAccessModifer);//protected access modifer can access in the child classes
            //Console.WriteLine(internalAccessModifer);/*internal access modifer can access within the project 
            //                                           even it does not access in the other project child classes */


            //Console.WriteLine(protectedInternalVar);/*It can acces within the project or outside of the project
            //                                         */

            //Console.WriteLine(publicVar);//it can access any where


        }

        static void Main()
        {
            ClassC accesschild = new ClassC();
            accesschild.DisplayclassC();
        }






    }
}


