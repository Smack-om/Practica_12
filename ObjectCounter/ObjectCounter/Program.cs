using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectCounter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ObjectCounter counter1 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter counter2 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter counter3 = new ObjectCounter();
            ObjectCounter.Show();
            ObjectCounter counter4 = new ObjectCounter();
            ObjectCounter.Show();
            Console.ReadKey();
        }
    }
}
