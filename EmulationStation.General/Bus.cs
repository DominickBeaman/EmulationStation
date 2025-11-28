using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace General
{
    public class Bus
    {
        private List<IBusAddressable> _busAddressables = new List<IBusAddressable>();

        public void AddAddressable(IBusAddressable addressable)
        {
            if (!_busAddressables.Contains(addressable))
            {
                _busAddressables.Add(addressable);
            }
        }

        public byte GetAtAddress(ushort address)
        {
            foreach(var addressable in _busAddressables)
            {
                if (address >= addressable.MinAddress && address < addressable.MaxAddress)
                {
                    return addressable.Get(address);
                }
            }

            return 0;
        }

        public void PutAtAddress(ushort address, byte val)
        {
            foreach (var addressable in _busAddressables)
            {
                if (address >= addressable.MinAddress && address < addressable.MaxAddress)
                {
                    addressable.Put(address, val);
                }
            }
        }
    }

    public interface IBusAddressable
    {
        public int MinAddress { get; }
        public int MaxAddress { get; }

        public byte Get(ushort address);
        public void Put(ushort address, byte value);
    }
}
