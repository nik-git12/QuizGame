using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGame
{
    public class Question
    {
        public string CityName { get; set; }
        public string CorrectImage { get; set; }
        public List<string> WrongImages { get; set; }

        public Question(string cityName, string correctImage, List<string> wrongImages)
        {
            CityName = cityName;
            CorrectImage = correctImage;
            WrongImages = wrongImages;
        }
    }
}
