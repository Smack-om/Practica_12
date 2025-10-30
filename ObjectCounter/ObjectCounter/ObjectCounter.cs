using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ObjectCounter
{
    internal class ObjectCounter
    {
        private static int count = 0;

        public ObjectCounter()
        {
            count++;
        }
        public static void Show()
        {
            Console.WriteLine($"Количество: {count}");
        }
    }
}
