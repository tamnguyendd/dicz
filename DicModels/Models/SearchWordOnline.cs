using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
{
    public class SearchWordOnline
    {
        public string keySearch { get; set; }
        public string hiragana { get; set; }
        public string googleMean { get; set; }

        public List<WordsModelObject> dicZData{ get; set; }
    }
}
