using Tema1_Notepad__.ViewModels;

namespace Tema1_Notepad__.Models
{
    public class FileModel : BaseViewModel
    {
        private string _fileName;
        private string _textContent;
        private string _filePath;
        private bool _isModified;

        public string FileName
        {
            get => _fileName;
            set { _fileName = value; OnPropertyChanged(); }
        }

        public string TextContent
        {
            get => _textContent;
            set
            {
                _textContent = value;
                IsModified = true; 
                OnPropertyChanged();
            }
        }

        public string FilePath { get; set; }

        public bool IsModified
        {
            get => _isModified;
            set { _isModified = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayName)); }
        }

        public string DisplayName => IsModified ? $"{FileName} *" : FileName;
    }
}