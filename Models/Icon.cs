using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Mdk0201_SRS1_Var2.Models
{
    /// <summary>
    /// Класс для представления иконки
    /// </summary>
    public class Icon
    {
        public string Name { get; private set; }
        public Point Position { get; set; }
        public Rectangle VisualElement { get; private set; }
        public string ImagePath { get; private set; }

        /// <summary>
        /// Конструктор иконки
        /// </summary>
        public Icon(string imagePath, int iconWidth = 64, int iconHeight = 64)
        {
            Position = new Point(0,0);
            ImagePath = imagePath;
            Name = System.IO.Path.GetFileNameWithoutExtension(imagePath);

            CreateVisualElement(iconWidth, iconHeight);
        }

        /// <summary>
        /// Создание визуального элемента иконки
        /// </summary>
        private void CreateVisualElement(int iconWidth, int iconHeight)
        {
            VisualElement = new Rectangle
            {
                Stroke = System.Windows.Media.Brushes.White,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Width = iconWidth,
                Height = iconHeight
            };

            //Создание кисти с изображением
            var imageBrush = new ImageBrush
            {
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top,
                ImageSource = new System.Windows.Media.Imaging.BitmapImage(
                    new System.Uri(ImagePath, System.UriKind.Absolute)),
                Stretch = Stretch.Uniform
            };

            VisualElement.Fill = imageBrush;
            VisualElement.RenderTransform = new TranslateTransform(
                Position.X, Position.Y);
        }
    }
}
