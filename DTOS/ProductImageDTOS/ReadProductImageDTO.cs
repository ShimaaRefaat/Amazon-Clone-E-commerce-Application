using Newtonsoft.Json;

namespace project.DTO.ReviewsDTO
{
    public class ReadProductImageDTO
    {


        public int? ImageID { get; set; }
        public string ImageURL { get; set; }
         public bool? IsPrimary { get; set; }
        //public int? ProductID { get; set; }



    }

    public class ImageUploadDTO
    {
        public IFormFile Image { get; set; }
    }

    public class SearchByImageDTO
    {
        public IFormFile Image { get; set; }
    }

    public static class ImageHelper
    {
        public static async Task<string> ConvertToBase64Async(IFormFile file)
        {
            using (var ms = new MemoryStream())
            {
                await file.CopyToAsync(ms);
                var imageBytes = ms.ToArray();
                return Convert.ToBase64String(imageBytes);
            }
        }
    }


    public class OpenAIPrediction
    {
        public string Label { get; set; }
        public float Confidence { get; set; }
    }


}