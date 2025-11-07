using SardinaCore.Core.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Sardina.Core
{
    public class ActivityHandler
    {
        
        private TextBlock _activityWidget;
        private bool isActive = false;

        private TcpServer tcpServer;

        public ActivityHandler(TextBlock activityWidget) 
        {
            _activityWidget = activityWidget;

            _activityWidget.Foreground = Brushes.Gray;

            _activityWidget.MouseEnter += _activityWidget_MouseEnter;
            _activityWidget.MouseLeave += _activityWidget_MouseLeave;
            _activityWidget.MouseLeftButtonDown += TextBlock_MouseLeftButtonDown;

            if (!isActive)
                _activityWidget.Text = "Невидим";

            tcpServer = new TcpServer();
            UIAppGlobal.TcpServer = tcpServer;
        }

        private void _activityWidget_MouseLeave(object sender, MouseEventArgs e)
        {
            _activityWidget.FontSize = 16;
        }

        private void _activityWidget_MouseEnter(object sender, MouseEventArgs e)
        {
            _activityWidget.FontSize = 18;
        }

        private async void TextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isActive = !isActive;

            _activityWidget.Text = isActive ? "Видим" : "Невидим";

            _activityWidget.FontSize = isActive ? 18 : 16;

            _activityWidget.Foreground = isActive ? Brushes.Green : Brushes.Gray;

            if(isActive && !tcpServer.IsActive())
            {
                await tcpServer.StartAsync();
            }

            if(!isActive && tcpServer.IsActive())
            {
                tcpServer.Stop();
            }
        }
    }
}
