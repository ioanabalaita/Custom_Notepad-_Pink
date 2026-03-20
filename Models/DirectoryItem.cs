using System.Collections.ObjectModel;

namespace Tema1_Notepad__.Models
{
    public class DirectoryItem
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public bool IsDirectory { get; set; }
       
        public ObservableCollection<DirectoryItem> Items { get; set; } = new ObservableCollection<DirectoryItem>();
    }
}