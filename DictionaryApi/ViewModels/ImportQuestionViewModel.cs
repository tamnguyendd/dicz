using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Dictionary.ViewModels
{
    public class ImportQuestionViewModel
    {
        /// <summary>Excel file</summary>
        public HttpPostedFileBase fileUpload { get; set; }
    }
}