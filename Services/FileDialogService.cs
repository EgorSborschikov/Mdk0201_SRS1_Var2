using Mdk0201_SRS1_Var2.Utils;
using Microsoft.Win32;

namespace Mdk0201_SRS1_Var2.Services
{
    /// <summary>
    /// Сервис для работы с диалоговыми окнами выбора файлов и папок
    /// </summary>
    public class FileDialogService : IFileDialogService
    {
        /// <summary>
        /// Открытие диалогового окна для выбора файла
        /// </summary>
        /// <param name="filter">Фильтр файлов (например: "JSON files|*.json")</param>
        /// <returns>Путь к выбранному файлу или null, если выбор отменен</returns>
        public string ShowOpenDialog(string filter = null)
        {
            var openFileDialog = new OpenFileDialog();

            if (!string.IsNullOrEmpty(filter))
            {
                openFileDialog.Filter = filter;
            }

            openFileDialog.CheckFileExists = true;
            openFileDialog.CheckPathExists = true;
            openFileDialog.Multiselect = false;

            bool? result = openFileDialog.ShowDialog();
            return result == true ? openFileDialog.FileName : null;
        }

        /// <summary>
        /// Открытие диалогового окна для сохранения файла
        /// </summary>
        /// <param name="filter">Фильтр файлов (например: "JSON files|*.json")</param>
        /// <returns>Путь для сохранения файла или null, если операция отменена</returns>
        public string ShowSaveDialog(string filter = null)
        {
            var saveFileDialog = new SaveFileDialog();

            if (!string.IsNullOrEmpty(filter))
            {
                saveFileDialog.Filter = filter;
            }

            saveFileDialog.OverwritePrompt = true;
            saveFileDialog.CheckPathExists = true;

            bool? result = saveFileDialog.ShowDialog();
            return result == true ? saveFileDialog.FileName : null;
        }

        /// <summary>
        /// Открытие диалогового окна для выбора папки
        /// </summary>
        /// <returns>Путь к выбранной папке или null, если выбор отменен</returns>
        public string ShowFolderDialog()
        {
            var openFileDialog = new OpenFileDialog();

            openFileDialog.ValidateNames = false;
            openFileDialog.CheckFileExists = false;
            openFileDialog.CheckPathExists = true;
            openFileDialog.FileName = "Выберите папку";

            bool? result = openFileDialog.ShowDialog();
            if (result == true)
            {
                // Возвращаем директорию из выбранного пути
                return System.IO.Path.GetDirectoryName(openFileDialog.FileName);
            }

            return null;
        }
    }
}
