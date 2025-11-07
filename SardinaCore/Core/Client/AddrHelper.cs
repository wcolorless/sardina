using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Client
{
    public class AddressHelper
    {
        public static List<IPAddress> CreateRange(IPAddress mask, IPAddress ip)
        {
            var result = new List<IPAddress>();
            result.Add(IPAddress.Parse("127.0.0.1"));
            var ips = GetAllIpsInSubnet(ip, mask);
            result.AddRange(ips);
            

            return result;
        }

        public static (IPAddress networkAddress, IPAddress broadcastAddress) GetNetworkAndBroadcast(IPAddress ip, IPAddress subnetMask)
        {
            byte[] ipBytes = ip.GetAddressBytes();
            byte[] maskBytes = subnetMask.GetAddressBytes();
            byte[] networkBytes = new byte[4];
            byte[] broadcastBytes = new byte[4];

            for (int i = 0; i < 4; i++)
            {
                networkBytes[i] = (byte)(ipBytes[i] & maskBytes[i]);
                broadcastBytes[i] = (byte)(networkBytes[i] | ~maskBytes[i]);
            }

            return (new IPAddress(networkBytes), new IPAddress(broadcastBytes));
        }

        public static IEnumerable<IPAddress> GetAllIpsInSubnet(IPAddress ip, IPAddress subnetMask)
        {
            var (networkAddress, broadcastAddress) = GetNetworkAndBroadcast(ip, subnetMask);

            byte[] networkBytes = networkAddress.GetAddressBytes();
            byte[] broadcastBytes = broadcastAddress.GetAddressBytes();

            uint start = BitConverter.ToUInt32(networkBytes.Reverse().ToArray(), 0);
            uint end = BitConverter.ToUInt32(broadcastBytes.Reverse().ToArray(), 0);

            // Пропускаем network и broadcast адреса
            for (uint current = start + 1; current < end; current++)
            {
                byte[] addressBytes = BitConverter.GetBytes(current);
                Array.Reverse(addressBytes);
                yield return new IPAddress(addressBytes);
            }
        }

        private static int GetSubnetSize(IPAddress subnetMask)
        {
            byte[] maskBytes = subnetMask.GetAddressBytes();
            int hostBits = 0;

            for (int i = 0; i < 4; i++)
            {
                hostBits += 8 - CountSetBits(maskBytes[i]);
            }

            return (int)Math.Pow(2, hostBits) - 2; // -2 для network и broadcast
        }

        private static int CountSetBits(byte b)
        {
            int count = 0;
            while (b > 0)
            {
                count += b & 1;
                b >>= 1;
            }
            return count;
        }
    }
}
