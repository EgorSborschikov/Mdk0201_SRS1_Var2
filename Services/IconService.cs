using Mdk0201_SRS1_Var2.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mdk0201_SRS1_Var2.Services
{
    /// <summary>
    /// Сервис для управления иконками
    /// </summary>
    public class IconService : IIconService
    {
        public List<Icon> Icons { get; }

        public IconService() 
        {
            Icons = new List<Icon>();
        }

        /// <summary>
        /// Загрузка всех изображений из указанной директории
        /// </summary>
        public void LoadIconsFromDirectory(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
                return;

            Icons.Clear();

            var imageExtensions = new[] { ".png", ".jpg", ".jpeg", ".bmp", ".gif" };
            var imageFiles = Directory.GetFiles(directoryPath)
                .Where(file => imageExtensions.Contains(Path.GetExtension(file).ToLower()))
                .ToArray();

            foreach (var imagePath in imageFiles)
            {
                var icon = new Icon(imagePath);
                Icons.Add(icon);
            }
        }

        public Icon GetIconByName(string name)
        {
            return Icons.FirstOrDefault(icon => icon.Name == name);
        }
    }
}
