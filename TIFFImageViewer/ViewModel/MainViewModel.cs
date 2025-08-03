using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.IO;
using System.Windows.Media.Imaging;  // تأكد من إضافة هذه المساحة
using Microsoft.Win32;  // مكتبة OpenFileDialog



namespace TIFFImageViewer.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand UploadCommand { get; }

        private string _statusMessage;
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(nameof(StatusMessage)); }
        }

        private BitmapImage _tiffImage;
        public BitmapImage TiffImage
        {
            get => _tiffImage;
            set { _tiffImage = value; OnPropertyChanged(nameof(TiffImage)); }
        }

        public MainViewModel()
        {
            UploadCommand = new RelayCommand(UploadGeoTiff);
        }

        private void UploadGeoTiff()
        {
            try
            {
                var openFileDialog = new OpenFileDialog { Filter = "TIFF files (*.tif)|*.tif" };
                if (openFileDialog.ShowDialog() == true)
                {
                    string fileName = openFileDialog.FileName;

                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fileName);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    TiffImage = bitmap;
                    StatusMessage = $"File {Path.GetFileName(fileName)} loaded successfully.";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error: {ex.Message}";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute();
        public void Execute(object parameter) => _execute();
    }
}
