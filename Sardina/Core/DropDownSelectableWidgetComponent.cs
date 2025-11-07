using SardinaCore.Core.Client;
using SardinaCore.Core.Hosts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace Sardina.Core
{
    public class DropDownSelectableWidgetComponent
    {
        private static List<HostInfo> AllHosts = new List<HostInfo>();


        public static async Task FindAndUpdateHosts(TextBlock statusBox)
        {
            // Обновляем статус в UI потоке
            await statusBox.Dispatcher.InvokeAsync(() =>
            {
                statusBox.Text = "Идёт поиск хостов...";
            });

            // Запускаем тяжелую операцию без блокировки UI
            var hosts = await Task.Run(async () => await FindClients.ScanHost());

            // Обновляем данные в UI потоке
            await statusBox.Dispatcher.InvokeAsync(() =>
            {
                AllHosts.Clear();
                AllHosts.AddRange(hosts);
                statusBox.Text = string.Empty;
            });
        }
        
        
        public static UIElement GetComponent()
        {
            var text = new TextBlock();
            text.Text = "Адресат";
            text.FontSize = 16;
            text.FontWeight = FontWeights.UltraLight;
            text.HorizontalAlignment = HorizontalAlignment.Center;
            text.VerticalAlignment = VerticalAlignment.Center;
            text.SnapsToDevicePixels = true;

            



            text.MouseLeftButtonDown += (obj, sender) => 
            {
                 


                var pop = new Popup();
                pop.IsOpen = true;
                pop.Placement = PlacementMode.Bottom;
                pop.HorizontalOffset = -120;
                pop.StaysOpen = true;
                pop.PlacementTarget = text;

                pop.MouseLeave += (obj, sender) => 
                {
                    pop.StaysOpen = false;
                    pop.IsOpen = false;
                };

                var border = new Border();
                pop.Child = border;
                border.BorderBrush = Brushes.Black;
                border.BorderThickness = new System.Windows.Thickness(1);
                border.Background = Brushes.White;

                border.Width = 300;
                border.Height = 200;

                var scroll = new ScrollViewer();
                scroll.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
                border.Child = scroll;

                var stackPanel = new StackPanel();
                scroll.Content = stackPanel;

                foreach (var host in AllHosts)
                {
                    var hostBorder = new Border();
                    hostBorder.DataContext = host;
                    hostBorder.Width = 298;
                    hostBorder.Height = 25;
                    hostBorder.Margin = new Thickness(1, 2, 1, 0);

                    hostBorder.BorderBrush = Brushes.Black;
                    hostBorder.BorderThickness = new System.Windows.Thickness(1);

                    var hostName = new TextBlock();
                    hostBorder.Child = hostName;
                    hostName.HorizontalAlignment = HorizontalAlignment.Center;
                    hostName.VerticalAlignment = VerticalAlignment.Center;
                    hostName.Text = $"{host.HostName} ({host.IPAddress})";
                    hostName.FontSize = 15;

                    stackPanel.Children.Add(hostBorder);

                    hostBorder.MouseLeftButtonDown += (obj, e) =>
                    {
                        UIAppGlobal.SelectedHost = host;
                        UIAppGlobal.StatusBlock.Dispatcher.Invoke(new Action(() =>
                        {
                            UIAppGlobal.StatusBlock.Text = $"Выбран хост: {host.IPAddress}";
                        }));

                        pop.StaysOpen = false;
                        pop.IsOpen = false;
                    };
                }
            };


            




            return text;
        }
    }
}
