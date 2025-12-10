using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.WindowsAPICodePack.Dialogs;

namespace WpfApp3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ChooseFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new CommonOpenFileDialog();
            dialog.IsFolderPicker = true;

            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                LoadImages(dialog.FileName);
            }
        }

        private void LoadImages(string folder)
        {
            GalleryPanel.Children.Clear();

            string[] files = Directory.GetFiles(folder, "*.*");

            foreach (var file in files)
            {
                if (!IsImage(file)) continue;

                BitmapImage img = new BitmapImage(new Uri(file));

                GalleryPanel.Children.Add(new Image
                {
                    Source = img,
                    Width = 150,
                    Margin = new Thickness(5)
                });
            }
        }

        private bool IsImage(string path)
        {
            string ext = Path.GetExtension(path).ToLower();
            return ext == ".jpg" || ext == ".jpeg" ||
                   ext == ".png" || ext == ".bmp" ||
                   ext == ".gif";
        }
    }
}
