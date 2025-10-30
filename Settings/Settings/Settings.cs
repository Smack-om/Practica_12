using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Settings
{
    internal class Settings
    {
        private static readonly string path;
        static Settings()
        {
            path = "/path/to/configuration/file.conf";
        }
        public static void ShowPath()
        {
            Console.WriteLine($"Путь к файлу конфигурации: {path}");
        }
    }
}
