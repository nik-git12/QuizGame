using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QuizGame
{
    public partial class QuestionPage : UserControl
    {
        public event Action<string> OnAnswerSelected;
        private System.Windows.Controls.Image[] imageControls;

        public QuestionPage()
        {
            InitializeComponent();
            imageControls = new System.Windows.Controls.Image[] { image1, image2, image3, image4 };
        }

        public void SetQuestion(Question question)
        {
            lblQuestion.Text = $"Выберите изображение города {question.CityName}";

            var allImages = new List<string> { question.CorrectImage };
            allImages.AddRange(question.WrongImages);

            Random rng = new Random();
            allImages = allImages.OrderBy(x => rng.Next()).ToList();

            for (int i = 0; i < 4; i++)
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(allImages[i], UriKind.RelativeOrAbsolute);
                    bitmap.EndInit();
                    imageControls[i].Source = bitmap;
                }
                catch
                {
                    imageControls[i].Source = CreateColorBitmap(GetColorForIndex(i));
                }

                imageControls[i].Tag = allImages[i];
            }

            ClearSelection();
        }

        private BitmapSource CreateColorBitmap(Color color)
        {
            var width = 200;
            var height = 150;
            var stride = width * 4;
            var pixels = new byte[height * stride];

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int index = y * stride + x * 4; 
                    pixels[index] = color.B;     
                    pixels[index + 1] = color.G; 
                    pixels[index + 2] = color.R; 
                    pixels[index + 3] = 255;    
                }
            }

            return BitmapSource.Create(width, height, 96, 96, PixelFormats.Bgra32, null, pixels, stride);
        }

        private Color GetColorForIndex(int index)
        {
            switch (index)
            {
                case 0: return Colors.Red;
                case 1: return Colors.Blue;
                case 2: return Colors.Green;
                default: return Colors.Gray;
            }
        }

        private void ClearSelection()
        {
            foreach (var image in imageControls)
            {
                var parent = image.Parent as Grid;
                if (parent != null)
                {
                    var border = parent.Children
                        .OfType<Border>()
                        .FirstOrDefault(b => b.Child == image);

                    if (border != null)
                    {
                        border.BorderThickness = new Thickness(0);
                    }
                }
            }
        }

        private void Image_MouseDown(object sender, MouseButtonEventArgs e)
        {
            ClearSelection();

            System.Windows.Controls.Image clickedImage = (System.Windows.Controls.Image)sender;

            var parent = clickedImage.Parent as Grid;
            if (parent != null)
            {
                var border = parent.Children
                    .OfType<Border>()
                    .FirstOrDefault(b => b.Child == clickedImage);

                if (border == null)
                {
                    border = new Border();
                    border.BorderBrush = Brushes.Black;
                    border.BorderThickness = new Thickness(3);

                    int index = parent.Children.IndexOf(clickedImage);
                    parent.Children.Remove(clickedImage);
                    border.Child = clickedImage;
                    parent.Children.Insert(index, border);
                }
                else
                {
                    border.BorderThickness = new Thickness(3);
                }
            }

            string selectedImage = clickedImage.Tag?.ToString() ?? "";
            OnAnswerSelected?.Invoke(selectedImage);
        }
    }
}