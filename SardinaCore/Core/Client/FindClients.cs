using SardinaCore.Core.Hosts;
using SardinaCore.Core.Protocol;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Client
{
    public class FindClients
    {
        public static async Task<List<HostInfo>> ScanHost()
        {
            var totalResult = new List<HostInfo>();
            var scanAddrs = new List<IPAddress>();



            // Создаем пул адресов для поиска приложения
            var skipNets = new List<string> { "v", "virtual", "pseudo", "loopback"  };

            foreach (NetworkInterface networkInterface in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (networkInterface.OperationalStatus != OperationalStatus.Up)
                    continue;

                if (skipNets.Any(x =>  networkInterface.Name.ToLower().Contains(x)))
                    continue;

                // Получаем IP свойства интерфейса
                IPInterfaceProperties ipProperties = networkInterface.GetIPProperties();

                foreach (UnicastIPAddressInformation ip in ipProperties.UnicastAddresses)
                {
                    // Ищем IPv4 адрес
                    if (ip.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        var mask = ip.IPv4Mask;
                        var addr = ip.Address;

                        scanAddrs.AddRange(AddressHelper.CreateRange(mask, addr));
                    }
                }

            }




            // Сканирование


            var result = new ConcurrentBag<HostInfo>();
            var tasks = new List<Task>();
            var semaphore = new SemaphoreSlim(100); // Ограничение  

            foreach (var addr in scanAddrs)
            {
                await semaphore.WaitAsync(); // Ждем свободный слот

                tasks.Add(Task.Run(async () =>
                {
                    try
                    {
                        using var client = new WorkTcpClient(addr.ToString(), 18413);
                        using var timeoutCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

                        await client.ConnectAsync(timeoutCts.Token);

                        if (client.IsConnected)
                        {
                            var echoCommandData = EchoCommand.GetCommand();
                            var response = await client.SendRequestAsync(echoCommandData);
                            var findedHostName = EchoAnswerCommand.GetHostName(response);

                            if (!string.IsNullOrEmpty(findedHostName))
                            {
                                result.Add(new HostInfo
                                {
                                    HostName = findedHostName,
                                    IPAddress = addr.ToString(),
                                });
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        // Логируем ошибку
                    }
                    finally
                    {
                        semaphore.Release(); // Освобождаем слот
                    }
                }));
            }

            await Task.WhenAll(tasks);

            totalResult.AddRange(result);
            return totalResult;
        }
    }
}
