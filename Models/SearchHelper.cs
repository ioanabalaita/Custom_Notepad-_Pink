using System;
using System.Collections.ObjectModel;
using System.Linq;
using Tema1_Notepad__.Models;

namespace Tema1_Notepad__ 
{
    public static class SearchHelper
    {
        public static void ExecuteReplace(
            string findText,
            string replaceText,
            bool searchInAllTabs,
            FileModel currentFile,
            ObservableCollection<FileModel> openFiles)
        {
            if (string.IsNullOrEmpty(findText)) return;

            if (searchInAllTabs)
            {
             
                foreach (var file in openFiles)
                {
                    if (file != null && !string.IsNullOrEmpty(file.TextContent))
                    {
                        file.TextContent = file.TextContent.Replace(findText, replaceText);
                    }
                }
            }
            else if (currentFile != null && !string.IsNullOrEmpty(currentFile.TextContent))
            {
               
                currentFile.TextContent = currentFile.TextContent.Replace(findText, replaceText);
            }
        }

        public static int ExecuteFind(string searchText, string fullText, int currentIndex)
        {
            if (string.IsNullOrEmpty(searchText) || string.IsNullOrEmpty(fullText))
                return -1;

        
            int index = fullText.IndexOf(searchText, currentIndex, StringComparison.OrdinalIgnoreCase);

           
            if (index == -1)
            {
                index = fullText.IndexOf(searchText, 0, StringComparison.OrdinalIgnoreCase);
            }

            return index;
        }


        public static int ExecuteFindPrevious(string searchText, string fullText, int currentIndex)
        {
            if (string.IsNullOrEmpty(searchText) || string.IsNullOrEmpty(fullText))
                return -1;


            int startSearchPos;
            if (currentIndex > 0)
            {
                startSearchPos = currentIndex - 1;
            }
            else
            {
                startSearchPos = 0;
            }


            int index = fullText.LastIndexOf(searchText, startSearchPos, StringComparison.OrdinalIgnoreCase);


            if (index == -1)
            {
                index = fullText.LastIndexOf(searchText, fullText.Length - 1, StringComparison.OrdinalIgnoreCase);
            }

            return index;

        }



    }
}