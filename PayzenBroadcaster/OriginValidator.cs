using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Broadcaster
{
    public class OriginValidator
    {
        public bool Validate(string key)
        {
            var listOrigin = new List<Origin>()
            {
                new Origin()
                {
                    Active = true,
                    Key = "262fc7c68474f00669af993d2d0d68e84a2e86ac7e89debd7e72f47faaad2048",
                    Mode = "sandbox",
                    Gateway = "payzen"
                },
                new Origin()
                {
                    Active = true,
                    Key = "247610f4dedd4ab7247d07dbda19c81ca9817f85820742cad49d407ffae9e4ed",
                    Mode = "live",
                    Gateway = "payzen"
                }
            };

            return listOrigin.Any(a => a.Active && a.Key == key);
        }
    }

    public class Origin
    {
        public string Key { get; set; }
        public bool Active { get; set; }
        public string Mode { get; set; }
        public string Gateway { get; set; }
    }
}
