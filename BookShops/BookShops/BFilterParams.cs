using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShops
{
    public class BFilterParams
    {
        public string Name { get; set;}
        public int Language_id { get; set; }
        public int Author_id { get; set; }
        public int Publish_id { get; set; }
        public int Year_publish { get; set; }
        public BFilterParams()
        {
            Name = null;
            Language_id = Author_id = 
                Publish_id = Year_publish = -1;
        }
        public BFilterParams(string name, int language_id,
            int author_id, int publish_id, int year_publish)
        {
            Name = name;
            Language_id = language_id;
            Author_id = author_id;
            Publish_id = publish_id;
            Year_publish = year_publish;
        }

        public bool isEqual(BFilterParams f)
        {
            return f.Name == Name &&
                    f.Language_id == Language_id &&
                    f.Author_id == Author_id &&
                    f.Publish_id == Publish_id &&
                    f.Year_publish == Year_publish;


        }
    }
}
