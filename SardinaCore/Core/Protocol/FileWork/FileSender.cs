using SardinaCore.Core.Client;
using SardinaCore.Core.Hosts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SardinaCore.Core.Protocol.FileWork
{
    public class FileSender
    {
        public void StartSender(string path, string addr)
        {
            var parameters = new SenderParams
            { 
                Path = path, 
                Addr = addr 
            };


            var thread = new Thread(SendFile);
            thread.Start(parameters); 
        }
        
        private void SendFile(object parameters)
        {
            SessionStatistics.FileSendCount++;
            Task.Run(async () =>
            {
                var sendParams = parameters as SenderParams;
                var parts = await FileShredder.UnpackFileAsync(sendParams.Path);

                AppGlobal.TotalPart = parts.Select(x => x.Data.Length).Sum();
                AppGlobal.CurrentPart = 0;
                AppGlobal.ShowReceiveDataDelegate();

                for (var i = 0; i < parts.Count; i++)
                {
                    var part = parts[i];

                    try
                    {
                        

                        
                        var repeat = 3;

                        while (repeat > 0)
                        {
                            
                            using var client = new WorkTcpClient(sendParams.Addr.ToString(), 18413);
                            using var timeoutCts = new CancellationTokenSource(TimeSpan.FromMilliseconds(30000));
                            await client.ConnectAsync(timeoutCts.Token);

                            if (client.IsConnected)
                            {
                                var partData = FilePartCommand.GetCommand(part);
                                SessionStatistics.SendBytes += part.Data.Length;
                                var response = await client.SendRequestAsync(partData);
                                var isOkAnswer = FilePartAnswerCommand.IsOkAnswer(response);

                                if (isOkAnswer)
                                {
                                    AppGlobal.CurrentPart += part.Data.Length;
                                    break;
                                }
                                else
                                {
                                    repeat--;
                                    continue;
                                }
                            }
                            
                        } 
                    }
                    catch (Exception e)
                    {
                        // Логируем ошибку
                    }
                }

                AppGlobal.HideSendDataDelegate();

            }).Wait();

            
        }
    }

    public class SenderParams
    {
        public string Path { get; set; }
        public string Addr { get; set; }
    }
}
