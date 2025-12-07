using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_A
{
     class ClassA
    {
        private string privateAccessmodifer = "These is the Private access modifer. It can only access within the class";
        protected string proctectedAccessModifer = "These is the protected Access Modifer. It can access only Derived classes";
        internal string internalAccessModifer = "These is the internal Access Modifer .It can access only within the Project(Assmbly)";
        protected internal string protectedInternalVar = "Protected Internal: Accessible in same assembly or derived class of another Assembly.";
        public string publicVar = "Public: Accessible everywhere.";


        void DisplayAccessmembers()
        {
            Console.WriteLine($"Private Access modifer{ privateAccessmodifer}");
            Console.WriteLine($"Protected Access modifer{proctectedAccessModifer}");
            Console.WriteLine($"internal Access Modifer{internalAccessModifer}");
            Console.WriteLine($"internal Access Modifer{protectedInternalVar}");
            Console.WriteLine($"public Access Modifer{publicVar}");

        }

        static void Main()
        {
            ClassA AcessModifer=new ClassA();
            AcessModifer.DisplayAccessmembers();
            
        }
    }
}
