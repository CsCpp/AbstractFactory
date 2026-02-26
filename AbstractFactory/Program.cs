
using AbstractFactory.AbstractFactoryImplementation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AbstractFactory
{
    internal class Program
    {
        public static int count = 1;

        static void Main(string[] args)
        {
            IAutoFactory factory;
            factory = new CarFactory();
            var auto = new Auto(factory);
            var speed = 30.0;
           
            auto.Moved += AutoMoved;
            auto.Start(speed);
            Console.WriteLine(auto.ToString());
        }

        private static void AutoMoved(object sender, double e)
        {
            
            var x = (int)e;
            Console.WriteLine($"Пройдено к {count} часу - {x}  km. \n");
            Thread.Sleep(500);
            count++;
        }
    }
}
