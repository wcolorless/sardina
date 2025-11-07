using Microsoft.Win32;
using Sardina.Core;
using SardinaCore.Core;
using SardinaCore.Core.Hosts;
using SardinaCore.Core.Protocol.FileWork;
using SardinaCore.Core.Settings;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Sardina
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ActivityHandler ActivityHandler;
        private FileSender FileSender;
        private System.Timers.Timer netTimer;

        public MainWindow()
        {
            InitializeComponent();

            UIAppGlobal.StatusBlock = StatusTextBlock;
            ActivityHandler = new ActivityHandler(ActivityWidget);
            FileSender = new FileSender();

            netTimer = new System.Timers.Timer() { Interval = 100 };

            netTimer.Elapsed += (obj, e) =>
            {
                UIAppGlobal.StatusBlock.Dispatcher.Invoke(new Action(() =>
                {
                    var onePercent = ((double)AppGlobal.TotalPart / 100);
                    var currentPercent = ((double)(AppGlobal.CurrentPart + 1) / onePercent);
                    
                    UIAppGlobal.StatusBlock.Text = $"Процесс: {currentPercent.ToString("###")}%";

                    if(AppGlobal.TotalPart == (AppGlobal.CurrentPart + 1) && AppGlobal.TotalPart > 0)
                    {
                        UIAppGlobal.StatusBlock.Text = string.Empty;
                        netTimer.Stop();
                    }
                }));

                StatisticWidget.Draw(StatisticContainer);
            };

            AppGlobal.ShowReceiveDataDelegate = ActivateTimer;
            AppGlobal.HideSendDataDelegate = StopTimer;

            var settings = AppSettings.GetSettings();

            if(settings != null)
            {
                AppGlobal.Settings = settings;
            }
            else
            {
                settings = new AppSettings();
                settings.MyHostName = HostInfo.GetMyHostName();

                AppSettings.UpdateSettings(settings);
            }

            HostNameBox.Text = settings.MyHostName;

            AnyHostContainer.Child = DropDownSelectableWidgetComponent.GetComponent();

            EarlyReceivedFilesProvider.Draw(ExistingFilesContainer);
            StatisticWidget.Draw(StatisticContainer);
        }

        private void ActivateTimer()
        {
            netTimer.Start();
        }

        private void StopTimer()
        {
            UIAppGlobal.StatusBlock.Dispatcher.Invoke(new Action(() =>
            {
                UIAppGlobal.StatusBlock.Text = string.Empty;
            }));
            netTimer.Stop();
        }

        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is Grid)
            {
                DragMove();
            }
        }


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Image_MouseEnter(object sender, MouseEventArgs e)
        {
            var closeWidget = sender as Image;
            closeWidget.Height = 31;
            closeWidget.Width = 31;
        }

        private void Image_MouseLeave(object sender, MouseEventArgs e)
        {
            var closeWidget = sender as Image;
            closeWidget.Height = 30;
            closeWidget.Width = 30;
        }

        private async void RefreshImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            RefreshImage.Source = ImageHelper.SetImage("res/inProgress.png");
            await DropDownSelectableWidgetComponent.FindAndUpdateHosts(StatusTextBlock);
            RefreshImage.Source = ImageHelper.SetImage("res/refresh.png");
        }

        private async void FileRegion_Drop(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                // Получаем массив путей к файлам
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);

                var file = files.FirstOrDefault();

                if (file != null)
                {
                    if (UIAppGlobal.SelectedHost != null)
                    {
                        netTimer.Start();
                        FileSender.StartSender(file, UIAppGlobal.SelectedHost.IPAddress);
                    }
                    else
                    {
                        StatusTextBlock.Text = "Необходимо выбрать хост получатель";
                    }
                }

                e.Handled = true;
            }
        }

        private void FileRegion_PreviewDragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effects = DragDropEffects.Copy;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void SendTextBlock_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == true)
            {
                var selectedFilePath = ofd.FileName;
                if (UIAppGlobal.SelectedHost != null)
                {
                    netTimer.Start();
                    FileSender.StartSender(selectedFilePath, UIAppGlobal.SelectedHost.IPAddress);
                }
                else
                {
                    StatusTextBlock.Text = "Необходимо выбрать хост получатель";
                }
            }
        }

        private void SendTextBlock_MouseEnter(object sender, MouseEventArgs e)
        {
            var block = sender as TextBlock;
            if (block != null)
            {
                block.Opacity = 1;
            }
            e.Handled = true;
        }

        private void SendTextBlock_MouseLeave(object sender, MouseEventArgs e)
        {
            var block = sender as TextBlock;
            if (block != null)
            {
                block.Opacity = 0.4;
            }
            e.Handled = true;
        }

        private void HostNameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var box = sender as TextBox;
            if (box != null)
            {
                AppGlobal.Settings.MyHostName = box.Text;
                AppSettings.UpdateSettings(AppGlobal.Settings);
            }
        }
    }
}