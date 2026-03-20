using System.Collections.ObjectModel;
using Tema1_Notepad__.Models;
using Tema1_Notepad__.Commands;
using System.Windows.Input;
using Microsoft.Win32; 
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace Tema1_Notepad__.ViewModels
{
    public class MainViewModel : BaseViewModel
    {

        public ObservableCollection<FileModel> OpenFiles { get; set; }

        private FileModel _currentFile;
        public FileModel CurrentFile
        {
            get => _currentFile;
            set { _currentFile = value; OnPropertyChanged(); }
        }

        public ICommand NewFileCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand SaveAsCommand { get; }
        public ICommand OpenFileCommand { get; }
        public ICommand CloseAllCommand { get; }
        public ObservableCollection<DirectoryItem> RootNodes { get; set; }
        public ICommand OpenFolderCommand { get; }
        public ICommand OpenFileFromExplorerCommand { get; }
        public ICommand CopyPathCommand { get; }
        public ICommand CreateFileInFolderCommand { get; }
        private string _folderToCopy; 
        public ICommand CopyFolderCommand { get; }
        public ICommand PasteFolderCommand { get; }
        public ICommand CloseTabCommand { get; }
        public ICommand FindCommand { get; }
        public ICommand ReplaceCommand { get; }
        public ICommand ReplaceAllCommand { get; set; }
        public ICommand FindPreviousCommand { get; }
        private string _findText;
        public string FindText
        {
            get => _findText;
            set { _findText = value; OnPropertyChanged(); }
        }

        private string _replaceText;
        public string ReplaceText
        {
            get => _replaceText;
            set { _replaceText = value; OnPropertyChanged(); }
        }

        private bool _searchInAllTabs;
        public bool SearchInAllTabs
        {
            get => _searchInAllTabs;
            set { _searchInAllTabs = value; OnPropertyChanged(); }
        }
        private int _lastIndex = 0;
        public ICommand OpenFindReplaceCommand { get; }
        public ICommand AboutCommand { get; }


        private Visibility _explorerVisibility = Visibility.Visible;
        public Visibility ExplorerVisibility
        {
            get => _explorerVisibility;
            set { _explorerVisibility = value; OnPropertyChanged(); }
        }

        private readonly string _settingsFile = "app_settings.txt";
        private bool _isStandardChecked = false;
        public bool IsStandardChecked
        {
            get => _isStandardChecked;
            set
            {
                if (_isStandardChecked != value)
                {
                    _isStandardChecked = value;
                    OnPropertyChanged();
                    ExplorerVisibility = value ? Visibility.Collapsed : Visibility.Visible;

                    try
                    {
                        System.IO.File.WriteAllText(_settingsFile, value.ToString());
                    }
                    catch {  }
                }
            }
        }

        public ICommand StandardViewCommand { get; }
        public ICommand ExplorerViewCommand { get; }



        public MainViewModel()
        {
            LoadViewSettings();

            OpenFiles = new ObservableCollection<FileModel>();

            NewFileCommand = new RelayCommand(obj => CreateNewFile());
            SaveCommand = new RelayCommand(obj => SaveFile(CurrentFile), obj => CurrentFile != null);
            SaveAsCommand = new RelayCommand(obj => SaveFileAs(CurrentFile), obj => CurrentFile != null); 
            ExitCommand = new RelayCommand(obj => System.Windows.Application.Current.Shutdown());
            OpenFileCommand = new RelayCommand(obj => OpenFile());
            RootNodes = new ObservableCollection<DirectoryItem>();
            OpenFolderCommand = new RelayCommand(obj => OpenFolderExplorer());
            OpenFileFromExplorerCommand = new RelayCommand(obj => OpenFileFromExplorer(obj as DirectoryItem));

            CopyFolderCommand = new RelayCommand(obj => {
             
                if (obj is DirectoryItem item && item.IsDirectory)
                {
                    _folderToCopy = item.Path;
                }
            });

            PasteFolderCommand = new RelayCommand(
                    obj => PasteFolder(obj as DirectoryItem),
                     obj => !string.IsNullOrEmpty(_folderToCopy) 
            );

            CopyPathCommand = new RelayCommand(obj => {
                if (obj is DirectoryItem item)
                {
                    System.Windows.Clipboard.SetText(item.Path);
                }
            });

            
            CreateFileInFolderCommand = new RelayCommand(obj => CreateFileInFolder(obj as DirectoryItem));

            CloseAllCommand = new RelayCommand(obj =>
            {
                if (obj is FileModel file)
                {
                    CloseSingleFile(file);
                }
                else
                {
                    var filesToClose = OpenFiles.ToList();

                    foreach (var f in filesToClose)
                    {
                        bool closed = CloseSingleFile(f);

                    }
                }
            });


            
            FindCommand = new RelayCommand(obj => ExecuteFind());

            FindPreviousCommand = new RelayCommand(param => ExecuteFindPrevious());


            ReplaceCommand = new RelayCommand(obj =>
            {
                SearchHelper.ExecuteReplace(FindText, ReplaceText, SearchInAllTabs, CurrentFile, OpenFiles);
            });

            ReplaceAllCommand = new RelayCommand(obj => {
                SearchHelper.ExecuteReplace(FindText, ReplaceText, true, CurrentFile, OpenFiles);
                System.Windows.MessageBox.Show("Replace completed in all open tabs.", "Done");
            }, obj => !string.IsNullOrEmpty(FindText));

            OpenFindReplaceCommand = new RelayCommand(obj => {
                var win = new FindReplaceWindow();
                win.DataContext = this; 
                win.Owner = System.Windows.Application.Current.MainWindow;
                win.Show(); 
            });

            AboutCommand = new RelayCommand(obj => {
                System.Windows.MessageBox.Show("Name: Balaita Ioana\nGroup: 10LF241\nEmail: ioana.balaita@student.unitbv.ro", "About");
            });

            StandardViewCommand = new RelayCommand(obj => {
                IsStandardChecked = !IsStandardChecked;           
            });

            ExplorerViewCommand = new RelayCommand(obj => {
                IsStandardChecked = false;
            });

            CreateNewFile();
        }

        private void LoadViewSettings()
        {
            
            if (System.IO.File.Exists(_settingsFile))
            {
                try
                {
                    string content = System.IO.File.ReadAllText(_settingsFile);
                    if (bool.TryParse(content, out bool savedState))
                    {
                        _isStandardChecked = savedState;
                    }
                }
                catch
                {
                    _isStandardChecked = false;
                }
            }
            else
            {
                _isStandardChecked = false; 
            }

            ExplorerVisibility = _isStandardChecked ? Visibility.Collapsed : Visibility.Visible;
        }

        private void CreateNewFile()
        {
            int count = OpenFiles.Count + 1;
            var newFile = new FileModel
            {
                FileName = $"File {count}",  
                TextContent = "",
                IsModified = false
            };
            OpenFiles.Add(newFile);
            CurrentFile = newFile; 
        }

        private void SaveFileAs(FileModel file)
        {
            if (file == null) return;

            var saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = file.FileName, 
                DefaultExt = ".txt",
                Filter = "Text documents (.txt)|*.txt|All files (*.*)|*.*"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                   
                    System.IO.File.WriteAllText(saveFileDialog.FileName, file.TextContent);

                    file.FilePath = saveFileDialog.FileName;
                    file.FileName = System.IO.Path.GetFileName(saveFileDialog.FileName);

                    file.IsModified = false;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show("Error saving: " + ex.Message);
                }
            }
        }

        private void SaveFile(FileModel file)
        {
            if (file == null) return;

            if (string.IsNullOrEmpty(file.FilePath))
            {
               
                SaveFileAs(file);
            }
            else
            {
                System.IO.File.WriteAllText(file.FilePath, file.TextContent);
                file.IsModified = false;
            }
        }

        private void OpenFile()
        {
            
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

           
            if (openFileDialog.ShowDialog() == true)
            {
                
                string content = File.ReadAllText(openFileDialog.FileName);

                
                var newFile = new FileModel
                {
                    FileName = Path.GetFileName(openFileDialog.FileName),
                    FilePath = openFileDialog.FileName,
                    TextContent = content,
                    IsModified = false 
                };

                OpenFiles.Add(newFile);
                CurrentFile = newFile;
            }
        }

        private async void OpenFolderExplorer()
        {
            var dialog = new Microsoft.Win32.OpenFolderDialog();
            if (dialog.ShowDialog() == true)
            {
                var rootItem = await Task.Run(() => CreateDirectoryItem(dialog.FolderName));
                RootNodes.Add(rootItem);
            }
        }

        private DirectoryItem CreateDirectoryItem(string path)
        {
            var item = new DirectoryItem
            {
                Name = System.IO.Path.GetFileName(path),
                Path = path,
                IsDirectory = true
            };

            try
            {
                foreach (var dir in System.IO.Directory.GetDirectories(path))
                {
                    item.Items.Add(CreateDirectoryItem(dir));
                }
               
                foreach (var file in System.IO.Directory.GetFiles(path))
                {
                    item.Items.Add(new DirectoryItem
                    {
                        Name = System.IO.Path.GetFileName(file),
                        Path = file,
                        IsDirectory = false
                    });
                }
            }
            catch {  }

            return item;
        }

        private void OpenFileFromExplorer(DirectoryItem item)
        {
         
            if (item != null && !item.IsDirectory)
            {
                try
                {
                    string content = File.ReadAllText(item.Path);

                    var newFile = new FileModel
                    {
                        FileName = item.Name,
                        FilePath = item.Path,
                        TextContent = content,
                        IsModified = false
                    };

                    OpenFiles.Add(newFile);
                    CurrentFile = newFile;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Could not open the file: {ex.Message}");
                }
            }
        }

        private void CreateFileInFolder(DirectoryItem folder)
        {
            if (folder == null || !folder.IsDirectory) return;

            int nextNumber = 1;
            string newFileName;
            string newFilePath;

            do
            {
                newFileName = $"NewFile_{nextNumber}.txt";
                newFilePath = System.IO.Path.Combine(folder.Path, newFileName);
                nextNumber++;
            } while (System.IO.File.Exists(newFilePath));

            try
            {
                System.IO.File.WriteAllText(newFilePath, "");

                folder.Items.Add(new DirectoryItem
                {
                    Name = newFileName,
                    Path = newFilePath,
                    IsDirectory = false
                });
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Failed to create: " + ex.Message);
            }
        }

        private async void PasteFolder(DirectoryItem targetFolder)
        {
            if (targetFolder == null || !targetFolder.IsDirectory || string.IsNullOrEmpty(_folderToCopy)) return;

            try
            {
                string folderName = Path.GetFileName(_folderToCopy);
                string destPath = Path.Combine(targetFolder.Path, folderName);

               
                await Task.Run(() => CopyDirectoryRecursively(_folderToCopy, destPath));
                var newItem = await Task.Run(() => CreateDirectoryItem(destPath));
                targetFolder.Items.Add(newItem);

            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CopyDirectoryRecursively(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

           
            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string destSubDir = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDirectoryRecursively(dir, destSubDir);
            }
        }


        private bool CloseSingleFile(FileModel file)
        {
            if (file == null) return false;

            if (file.IsModified)
            {
                var result = MessageBox.Show($"File {file.FileName} has unsaved changes. Save?", "Save", MessageBoxButton.YesNoCancel);
                if (result == MessageBoxResult.Cancel) return false;
                if (result == MessageBoxResult.Yes) SaveFile(file);
            }

            OpenFiles.Remove(file);
            if (OpenFiles.Count == 0) CreateNewFile();
            return true;
        }

        private void ExecuteFind()
        {
          
            if (CurrentFile == null || string.IsNullOrEmpty(FindText)) return;

            int index = SearchHelper.ExecuteFind(FindText, CurrentFile.TextContent, _lastIndex);

            if (index != -1)
            {
                var window = System.Windows.Application.Current.MainWindow;
                var focusedElement = FocusManager.GetFocusedElement(window);

                if (focusedElement is TextBox tb)
                {
                    tb.Focus();
                    tb.Select(index, FindText.Length);
                    tb.ScrollToLine(tb.GetLineIndexFromCharacterIndex(index)); 
                }

                _lastIndex = index + FindText.Length;
            }
            else
            {
                System.Windows.MessageBox.Show("The word was not found.");
                _lastIndex = 0; 
            }
        }

        private void ExecuteFindPrevious()
        {
            if (CurrentFile == null || string.IsNullOrEmpty(FindText)) return;

            int startPos = _lastIndex >= FindText.Length ? _lastIndex - FindText.Length : 0;

            int index = SearchHelper.ExecuteFindPrevious(FindText, CurrentFile.TextContent, startPos);

            if (index != -1)
            {
                var window = System.Windows.Application.Current.MainWindow;
                var focusedElement = FocusManager.GetFocusedElement(window);

                if (focusedElement is TextBox tb)
                {
                    tb.Focus();
                    tb.Select(index, FindText.Length);
                    tb.ScrollToLine(tb.GetLineIndexFromCharacterIndex(index));
                }

                _lastIndex = index + FindText.Length;
            }
            else
            {
                System.Windows.MessageBox.Show("The word was not found.");
                _lastIndex = 0;
            }
        }


    }
}