using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace collection_tracker_estradac.Dto
{
    public class ComicResponseDto
    {
        public int Id {get;set;}
        public string Character {get;set;} =string.Empty;
        public string Title {get;set;} =string.Empty;
        public int Issue {get;set;}
        public bool isGraded {get;set;}
    }
}