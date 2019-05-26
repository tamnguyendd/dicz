using FileHelpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
{
    public class ImportQuestionModelView
    {
        public string rowIndex{ get; set; }

        /// <summary>Japanese level</summary>
        [Display(Name = TextLabel.level)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        public int? level_id { get; set; }

        /// <summary>Chapter</summary>
        [Display(Name = TextLabel.chapter)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        public int? chapter_id { get; set; }

        /// <summary>PartNo</summary>
        [Display(Name = TextLabel.part)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        public int? part_no { get; set; }

        /// <summary>Part Description</summary>
        [Display(Name = TextLabel.part_description)]
        [MaxLength(100, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string part_description { get; set; }

        /// <summary>Question No</summary>
        [Display(Name = TextLabel.question)]
        [Required(ErrorMessage = ErrorMsg.VuiLongNhap)]
        public int? question_no { get; set; }

        /// <summary>Question Description</summary>
        [Display(Name = TextLabel.question_description)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string question_description { get; set; }

        /// <summary>Option A</summary>
        [Display(Name = TextLabel.option_A)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string option_A { get; set; }

        /// <summary>Option B</summary>
        [Display(Name = TextLabel.option_B)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string option_B { get; set; }

        /// <summary>Option C</summary>
        [Display(Name = TextLabel.option_C)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string option_C { get; set; }

        /// <summary>Option D</summary>
        [Display(Name = TextLabel.option_D)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string option_D { get; set; }

        /// <summary>Answer</summary>
        [Display(Name = TextLabel.answer)]
        [MaxLength(200, ErrorMessage = ErrorMsg.NhapItHonKyTu)]
        public string answer { get; set; }
    }
}
