using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models.Quesion
{
    public class QuestionViewModel
    {
        public int id { get; set; }
        public int N_level { get; set; }
        public int chapter { get; set; }
        public int part { get; set; }
        public string part_desc { get; set; }
        public int question { get; set; }
        public string question_desc { get; set; }
        public string option_A { get; set; }
        public string option_B { get; set; }
        public string option_C { get; set; }
        public string option_D { get; set; }
        public string answer { get; set; }
    }
}
