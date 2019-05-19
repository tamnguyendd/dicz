using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DicModels.Models
{
    public class WordsModel
    {
        public int id { get; set; }

        [Display(Name = TextLabel.TuVung)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        [MaxLength(3500, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string name { get; set; }

        [Display(Name = TextLabel.YNghia)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        [MaxLength(3500, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string mean { get; set; }

        [Display(Name = TextLabel.KhongHienChoNguoiKhac)]
        public bool isPrivate { get; set; } = false;
    }

    public class WordsModelView
    {
        [Display(Name = TextLabel.TuVung)]
        [MaxLength(3500, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string searchMyWord { get; set; }

        [NotMapped]
        public List<WordsModelObject> listWords { get; set; }
    }

    public class SearchWordModel
    {
        public string searchMyWord { get; set; }
    }

}