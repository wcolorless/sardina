using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace Sardina.Core
{
    public class EarlyReceivedFilesProvider
    {
        public static void Draw(WrapPanel container)
        {
            container.Children.Clear();
            container.Orientation = Orientation.Horizontal;
            container.ItemWidth = 100;
            container.ItemHeight = 85;

            var path = "C:\\Sardina";

            var files = Directory.GetFiles(path);

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);

                var grid = new Grid();
                grid.ToolTip = fileName;
                grid.Height = 75;
                grid.Width = 100;
                grid.Background = Brushes.Transparent;
                grid.MouseEnter += (obj, e) => { grid.Background = Brushes.Gray; };
                grid.MouseLeave += (obj, e) => { grid.Background = Brushes.Transparent; };
                container.Children.Add(grid);

                var row1 = new RowDefinition();
                row1.Height = new System.Windows.GridLength(60);
                grid.RowDefinitions.Add(row1);

                var row2 = new RowDefinition();
                row2.Height = new System.Windows.GridLength(15);
                grid.RowDefinitions.Add(row2);

                var image = new Image();
                RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
                Grid.SetRow(image, 0);
                grid.Children.Add(image);
                image.Source = ImageHelper.SetImage("res\\file.png", 100, 100);
                

                var title = new TextBlock() 
                { 
                    Text = new string(fileName.Take(50).ToArray()), 
                    FontSize = 11,
                    VerticalAlignment = System.Windows.VerticalAlignment.Top,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                    Width = 75,
                    TextWrapping = System.Windows.TextWrapping.WrapWithOverflow,
                };
                Grid.SetRow(title, 1);
                grid.Children.Add(title);

                var contextMenu = new ContextMenu();
                grid.ContextMenu = contextMenu;

                var openFolder = new MenuItem() { Header = "Открыть расположение" };
                contextMenu.Items.Add(openFolder);
                openFolder.Click += (obj, e) =>
                {
                    if (File.Exists(file))
                    {
                        var folder = Path.GetDirectoryName(file);
                        Process.Start("explorer.exe", $"/select,\"{file}\"");
                    }
                };

                var removeItem = new MenuItem() { Header = "Удалить" };
                contextMenu.Items.Add(removeItem);
                removeItem.Click += (obj, e) => 
                { 
                    File.Delete(file); 
                    container.Children.Remove(grid);
                };
            }
        }
    }
}
