using System.Collections.Generic;

namespace Zero1.Areas.Admin.Models
{
    public class AdminDashboardViewModel
    {
        public int SliderCount { get; set; }
        public int AboutCount { get; set; }
        public int ReferencesCount { get; set; }
        public int KnowHowCount { get; set; }
        public int DivisionCount { get; set; }
        public int ProjectCount { get; set; }
        public int ProjectPhotoCount { get; set; }
        public int SiteSettingCount { get; set; }
        public int UserCount { get; set; }

        public List<DashboardRecentItem> RecentProjects { get; set; } = new();
        public List<DashboardRecentItem> RecentDivisions { get; set; } = new();
        public List<DashboardRecentItem> RecentUsers { get; set; } = new();
    }

    public class DashboardRecentItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? SubTitle { get; set; }
        public string Url { get; set; }
    }
}