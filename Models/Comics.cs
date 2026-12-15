
namespace collection_tracker_estradac.Models
{
    public class Comics
    {
        public int Id {get;set;}
        public string Character {get;set;} =string.Empty;
        public string Title {get;set;} =string.Empty;
        public int Issue {get;set;}
        public bool isGraded {get;set;}
    }
}