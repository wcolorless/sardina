using SardinaCore.Core.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Server
{
    public class TcpServer : IDisposable
    {
        private TcpListener _listener;
        private CancellationTokenSource _cancellationTokenSource;
        private bool _isRunning;

        public int Port { get; } = 18413;

        public async Task StartAsync()
        {
            _cancellationTokenSource = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, Port);
            _listener.Start();
            _isRunning = true;

            try
            {
                while (_isRunning)
                {
                    var client = await _listener.AcceptTcpClientAsync(_cancellationTokenSource.Token);
                    _ = Task.Run(() => HandleClientAsync(client, _cancellationTokenSource.Token));
                }
            }
            catch (OperationCanceledException)
            {
                
            }
        }


        private async Task HandleClientAsync(TcpClient client, CancellationToken cancellationToken)
        {
             

            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    var buffer = new byte[4096];
         

                    var allData = new List<byte>();

                    var readCnt = new CancellationTokenSource(TimeSpan.FromSeconds(20));

                    while (!cancellationToken.IsCancellationRequested)
                    {
                        var bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, readCnt.Token);
                        if (bytesRead < buffer.Length)
                        {
                            allData.AddRange(buffer.ToList().Take(bytesRead));
                            break;
                        }

                        allData.AddRange(buffer.ToList().Take(bytesRead));
                        
                    }

                    var response = await CommandAnalyzer.ProcessAndGetAnswerAsync(allData.ToArray());
                     
                    await stream.WriteAsync(response, 0, response.Length, cancellationToken);
                }
            }
            catch (Exception ex)
            {
                
            }

            
        }

        public bool IsActive()
        {
            return _isRunning;
        }


        public void Stop()
        {
            _isRunning = false;
            _cancellationTokenSource?.Cancel();
            _listener?.Stop();
        }

        public void Dispose()
        {
            Stop();
            _cancellationTokenSource?.Dispose();
        }
    }
}
