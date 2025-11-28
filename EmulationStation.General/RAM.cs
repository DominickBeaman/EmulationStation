using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General
{
    public class RAM : IBusAddressable
    {
        private const int MEM_SIZE = 1 << 16;
        private byte[] _bytes = new byte[MEM_SIZE];

        public RAM()
        {
            for (int i = 0; i < MEM_SIZE; i++)
            {
                _bytes[i] = 0;
            }
        }

        public int MinAddress => 0;

        public int MaxAddress => MEM_SIZE;

        public byte Get(ushort address)
        {
            return _bytes[address];
        }

        public void Put(ushort address, byte val)
        {
            _bytes[address] = val;
        }
    }
}
