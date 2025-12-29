using Microsoft.Net.Http.Headers;

namespace BugTrackingSystem.API.Entities
{

    //Class ile bir KALIP tanımlıyoruz aga. Bu kalıbın özelliklerini de bu class içerisinde tanımlıyoruz.
    // Class kalıbının içerisi de Property olarak geçer.
    // get: okuyabilirsin, set: değer atayabilirsin.
    public class Bug
    {
        public int Id {get; set;}
        public string Title {get; set;} = string.Empty;
        public string Description {get; set;} = string.Empty;   
        public string Status {get; set;}
        public DateTime CreatedDate {get; set;}
        public DateTime? ClosedDate {get; set;}

// Constructor nedir? Nesne, Kalıp oluşturulduğunda otomatik olarak çalışır, Yani construct eder agam.
// Yani her değer oluştuğunda otomatik olarak değer atar.
        public Bug()
        {
            Status = "Open";
            CreatedDate = DateTime.Now;
        }
// Parametreli Constructor nedir agam? Title ve Description ile başlat yapıyoruz işte.
        public Bug(string title, string description)
        {
            Title = title;
            Description = description;
            Status = "Open";
            CreatedDate = DateTime.Now;
        }
    }
}