using Zero1.Entities;

namespace Zero1.Models
{
    public class HomepageVm
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public IEnumerable<References> References { get; set; }
        public IEnumerable<Project> Projects { get; set; }
        public IEnumerable<KnowHow> KnowHows { get; set; }
        public About about { get; set; }
        public HomepageVm() 
        { 
            Sliders = new List<Slider>();
            References = new List<References>();
            Projects = new List<Project>();
            KnowHows = new List<KnowHow>();
            about = new About();
        }
    }
}
