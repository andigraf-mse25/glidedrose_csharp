using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GildedRoseKata.Configuration
{
    public class AppConfiguration
    {
        public string GetFilePath()
        {
            return "C:\\source\\GlidedRose\\csharp.NUnit\\GildedRose\\Resources\\items.json";
        }

        public int ParseDays(string[] args)
        {
            const int defaultDays = 30;

            if (args.Length > 0 && int.TryParse(args[0], out int parsedDays))
            {
                return parsedDays + 1;
            }

            return defaultDays;
        }
    }
}
