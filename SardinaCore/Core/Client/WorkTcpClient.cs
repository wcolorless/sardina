using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SardinaCore.Core.Client
{
    public class WorkTcpClient : IDisposable
    {
        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private readonly string _host;
        private readonly int _port;
        private bool _isConnected;

        public bool IsConnected => _isConnected && _tcpClient?.Connected == true;

        public WorkTcpClient(string host, int port)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
            _port = port;
            _tcpClient = new TcpClient();
             
        }

        public async Task ConnectAsync(CancellationToken cancellationToken = default)
        {
            if (_isConnected)
                return;

            try
            {
                await _tcpClient.ConnectAsync(_host, _port, cancellationToken);
                _networkStream = _tcpClient.GetStream();
                _isConnected = true;

                
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Ошибка подключения к {_host}:{_port}", ex);
            }
        }

        public async Task<byte[]> SendRequestAsync(byte[] requestData, CancellationToken cancellationToken = default)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Клиент не подключен к серверу");

            if (requestData == null || requestData.Length == 0)
                throw new ArgumentException("Данные запроса не могут быть пустыми");

            try
            {
                // Устанавливаем таймауты
                _tcpClient.ReceiveTimeout = 2000; 
                _tcpClient.SendTimeout = 2000;    

                // Отправляем запрос
                await _networkStream.WriteAsync(requestData, 0, requestData.Length, cancellationToken);

                 

                // Читаем ответ
                using var memoryStream = new MemoryStream();
                var buffer = new byte[4096];

                // Читаем пока есть данные или пока не получим полный ответ
                while (true)
                {
                    // Ждем данные с таймаутом
                    int bytesRead = await _networkStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);

                    if (bytesRead == 0)
                    {
                        // Соединение закрыто сервером
                        break;
                    }

                    await memoryStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);

                    // Если прочитали меньше чем размер буфера - вероятно это конец сообщения
                    if (bytesRead < buffer.Length)
                    {
                        // Даем небольшую паузу чтобы проверить, не придут ли еще данные
                        await Task.Delay(100, cancellationToken);

                        // Если после паузы данных нет - выходим
                        if (!_networkStream.DataAvailable)
                            break;
                    }
                }

                var responseData = memoryStream.ToArray();
                 

                return responseData;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("Операция отменена");
                throw;
            }
            catch (IOException ex) when (ex.InnerException is SocketException sex &&
                                        sex.SocketErrorCode == SocketError.TimedOut)
            {
                Console.WriteLine("Таймаут операции");
                throw new TimeoutException("Таймаут при ожидании ответа от сервера", ex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка передачи данных: {ex.Message}");
                throw new InvalidOperationException("Ошибка при отправке/получении данных", ex);
            }
        }

        public async Task<byte[]> SendRequestAsync(byte[] requestData, TimeSpan timeout)
        {
            using var cts = new CancellationTokenSource(timeout);
            return await SendRequestAsync(requestData, cts.Token);
        }

        public void Disconnect()
        {
            _networkStream?.Close();
            _tcpClient?.Close();
            _isConnected = false;

            Console.WriteLine("Отключено от сервера");
        }

        public void Dispose()
        {
            Disconnect();
            _networkStream?.Dispose();
            _tcpClient?.Dispose();
        }
    }
}
