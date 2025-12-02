using System;

namespace McpClient
{
    class HelloPrinter
    {
        public void PrintHello()
        {
            Console.WriteLine("Hello");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var printer = new HelloPrinter();
            printer.PrintHello();
        }
    }
}
