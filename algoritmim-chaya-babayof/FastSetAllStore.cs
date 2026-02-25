using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace algoritmim_chaya_babayof
{
    public class FastSetAllStore
    {
        private struct Entry
        {
            public int Value;
            public int Timestamp;
        }

        private Dictionary<string, Entry> table = new Dictionary<string, Entry>();
        private int globalVal = 0;
        private int timeSet = -1; 
        private int timer = 0;

        public void Set(string key, int val)
        {
            timer++;
            table[key] = new Entry { Value = val, Timestamp = timer };
        }

        public int Get(string key)
        {
            if (!table.ContainsKey(key))
            {
                return globalVal;
            }

            Entry entry = table[key];

            if (entry.Timestamp < timeSet)
            {
                return globalVal;
            }

            return entry.Value;
        }

        public void SetAll(int val)
        {
            timer++;
            globalVal = val;
            timeSet = timer;
        }
    }
}
