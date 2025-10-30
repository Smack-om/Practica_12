using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ProgramConfig
{
    internal class ProgramConfig
    {
        private const string versia = "1.21.10";
        private const string name = "Smack";

        public static void ShowInfo()
        {
            Console.WriteLine($"Версия программы: {versia}, разработчик: {name}.");
        }
    }
}
