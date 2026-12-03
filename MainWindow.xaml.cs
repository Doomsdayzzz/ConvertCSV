using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;

namespace ConvertCSV;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window, INotifyPropertyChanged{
    private string selectedInputFolder = "";
    private string selectedOutputFolder = "";

    public string SelectedInputFolder {
        get { return selectedInputFolder; }
        set
        {
            selectedInputFolder = value;
            OnPropertyChanged("SelectedInputFolder");
        }
    }

    public string SelectedOutputFolder {
        get { return selectedOutputFolder; }
        set
        {
            selectedOutputFolder = value;
            OnPropertyChanged("SelectedOutputFolder");
        }
    }

    public ICommand SetInputPathCommand { get; }
    public ICommand SetOutputPathCommand { get; }
    public ICommand ConvertCommand { get; }

    public MainWindow() {
        InitializeComponent();
        DataContext = this;
        SetInputPathCommand = new RelayCommand(
            execute: (param) => {
                var dialog = new OpenFolderDialog {
                    Title = "Выберите папку",
                    InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true) {
                    SelectedInputFolder = dialog.FolderName;
                }
            }
        );


        SetOutputPathCommand = new RelayCommand(
            execute: (param) => {
                var dialog = new OpenFolderDialog {
                    Title = "Выберите папку",
                    InitialDirectory = selectedInputFolder,
                    Multiselect = false
                };

                if (dialog.ShowDialog() == true) {
                    SelectedOutputFolder = dialog.FolderName;
                }
            }
        );

        ConvertCommand = new AsyncRelayCommand(
            execute: async (param) => {
                if (string.IsNullOrEmpty(SelectedInputFolder)) {
                    MessageBox.Show("Выберите папку со входными файлами", "Ошибка", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                var inputFiles = Directory.GetFiles(SelectedInputFolder, "*.csv");
                var outputFiles = new List<string>();
                for (var i = 0; i < inputFiles.Length; i++) {
                    if (SelectedOutputFolder != "") {
                        outputFiles.Add(SelectedOutputFolder + "\\" + Path.GetFileNameWithoutExtension(inputFiles[i]) +
                                        "converted" + ".csv");
                    }
                    else {
                        string fullPath = Path.GetFullPath(inputFiles[i]);
                        string dir = Path.GetDirectoryName(fullPath );
                        string fileName = Path.GetFileNameWithoutExtension(fullPath);
                        string ext = Path.GetExtension(fullPath);
                        if (!Directory.Exists(dir + "\\out\\")) {
                            Directory.CreateDirectory(dir + "\\out\\");
                        }
                        outputFiles.Add(Path.Combine(dir+ "\\out\\", fileName + "converted" + ext));
                        Console.WriteLine(dir);
                    }
                }

                if (inputFiles.Length == 0) {
                    MessageBox.Show(SelectedInputFolder + " не содержит CSV-файлов", "Ошибка", MessageBoxButton.OK,
                        MessageBoxImage.Error);
                    return;
                }

                var options = new ParallelOptions {
                    // Ограничиваем до 4 одновременно обрабатываемых файлов
                    MaxDegreeOfParallelism = 4
                };

                // Метод Zip связывает каждый входной файл с соответствующим выходным в кортеж (input, output).
                var filePairs = inputFiles.Zip(outputFiles, (input, output) => (Input: input, Output: output));

                await Parallel.ForEachAsync(filePairs, options,
                    async (pair, cancellationToken) => { await CsvConverter.ConvertAsync(pair.Input, pair.Output); });
            }
        );
    }


    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null) {
        if (EqualityComparer<T>.Default.Equals(field, value)) return false;
        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void BtnIn_OnDragOver(object sender, DragEventArgs e) {
        bool isFolder = false;

        if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
            string[] paths = e.Data.GetData(DataFormats.FileDrop) as string[];

            // Проверяем, что перетаскивается хотя бы один элемент и все они являются папками
            // (если нужна строго одна папка, замените на: paths != null && paths.Length == 1 && Directory.Exists(paths[0]))
            if (paths != null && paths.Length == 1 && Directory.Exists(paths[0])) {
                isFolder = true;
            }
        }

        e.Effects = isFolder ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void BtnIn_OnDrop(object sender, DragEventArgs e) {
        if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) {
                string folderPath = paths.FirstOrDefault(Directory.Exists);
                if (!string.IsNullOrEmpty(folderPath)) {
                    SelectedInputFolder = folderPath;
                }
            }
        }
    }

    private void BtnOut_OnDragOver(object sender, DragEventArgs e) {
        bool isFolder = false;

        if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
            string[] paths = e.Data.GetData(DataFormats.FileDrop) as string[];

            if (paths != null && paths.Length == 1 && Directory.Exists(paths[0])) {
                isFolder = true;
            }

            Console.WriteLine("isFolder = " + isFolder);
        }
        else {
            Console.WriteLine("isFolder = " + isFolder);
        }

        e.Effects = isFolder ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private void BtnOut_OnDrop(object sender, DragEventArgs e) {
        if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] paths) {
                string folderPath = paths.FirstOrDefault(Directory.Exists);
                if (!string.IsNullOrEmpty(folderPath)) {
                    SelectedOutputFolder = folderPath;
                }
            }
        }
    }
}