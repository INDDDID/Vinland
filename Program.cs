using System;

namespace Vinland
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Vinland - Legacy .NET Framework 4.6.1 demo");
            string unusedVariable = "This variable is never used";
            var helper = new LegacyHelper();
            helper.DoWork();
        }
    }

    class LegacyHelper
    {
        public void DoWork()
        {
            Console.WriteLine("Done");
        }
    }
}