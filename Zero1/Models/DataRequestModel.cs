using Zero1.Entities;

namespace Zero1.Models
{
    public class DataRequestModel
    {
        public static SiteSetting SiteSetting { get; set; } = new SiteSetting();
        public static void ClearData()
        {
            
            SiteSetting = new SiteSetting();     // null yapma

        }
    }
}
