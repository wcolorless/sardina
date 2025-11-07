using SardinaCore.Core.Protocol.FileWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Sardina.Core
{
    public class StatisticWidget
    {
        public static void Draw(Grid container)
        {
            container.Dispatcher.Invoke(new Action(() =>
            {
                container.Children.Clear();
                var totalFileSent = new TextBlock()
                {
                    Text = $"Файлов отправлено: {SessionStatistics.FileSendCount}",
                    Opacity = 0.4,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                };
                totalFileSent.MouseEnter += (sender, e) => { totalFileSent.Opacity = 1; };
                totalFileSent.MouseLeave += (sender, e) => { totalFileSent.Opacity = 0.4; };
                Grid.SetRow(totalFileSent, 1);
                container.Children.Add(totalFileSent);

                var totalFileReceive = new TextBlock()
                {
                    Text = $"Файлов получено: {SessionStatistics.FileReceiveCount}",
                    Opacity = 0.4,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                };
                totalFileReceive.MouseEnter += (sender, e) => { totalFileReceive.Opacity = 1; };
                totalFileReceive.MouseLeave += (sender, e) => { totalFileReceive.Opacity = 0.4; };
                Grid.SetRow(totalFileReceive, 2);
                container.Children.Add(totalFileReceive);

                var totalBytesSent = new TextBlock()
                {
                    Text = $"Байт отправлено: {SessionStatistics.SendBytes}",
                    Opacity = 0.4,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                };
                totalBytesSent.MouseEnter += (sender, e) => { totalBytesSent.Opacity = 1; };
                totalBytesSent.MouseLeave += (sender, e) => { totalBytesSent.Opacity = 0.4; };
                Grid.SetRow(totalBytesSent, 3);
                container.Children.Add(totalBytesSent);

                var totalBytesReceive = new TextBlock()
                {
                    Text = $"Байт получено: {SessionStatistics.ReceiveBytes}",
                    Opacity = 0.4,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                };
                totalBytesReceive.MouseEnter += (sender, e) => { totalBytesReceive.Opacity = 1; };
                totalBytesReceive.MouseLeave += (sender, e) => { totalBytesReceive.Opacity = 0.4; };
                Grid.SetRow(totalBytesReceive, 4);
                container.Children.Add(totalBytesReceive);
            }));

            
        }
    }
}
