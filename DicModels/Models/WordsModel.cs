using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
{
    public class WordsModelObject
    {
        public int id { get; set; }
        public string name { get; set; }
        public string mean { get; set; }
        public int userId { get; set; }
        public System.DateTime insertDate { get; set; }
        public Nullable<System.DateTime> updateDate { get; set; }
        public bool delFlg { get; set; }
        public bool isPrivate { get; set; }
    }
}
