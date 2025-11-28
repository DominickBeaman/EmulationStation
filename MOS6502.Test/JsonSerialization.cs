using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS6502.Test
{
    public class JsonSerialization
    {
        public class Final
        {
            public int pc { get; set; }
            public int s { get; set; }
            public int a { get; set; }
            public int x { get; set; }
            public int y { get; set; }
            public int p { get; set; }
            public List<List<int>> ram { get; set; }
        }

        public class Initial
        {
            public int pc { get; set; }
            public int s { get; set; }
            public int a { get; set; }
            public int x { get; set; }
            public int y { get; set; }
            public int p { get; set; }
            public List<List<int>> ram { get; set; }
        }

        public class Root
        {
            public string name { get; set; }
            public Initial initial { get; set; }
            public Final final { get; set; }
            public List<List<object>> cycles { get; set; }
        }

        public static List<Root> GetTests(string type)
        {
            var json = File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Tests", $"{type}.json"));

            return JsonConvert.DeserializeObject<List<Root>>(json)!;
        }
    }
}
