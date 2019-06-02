using DicModels.Models.ImportFile;
using FileHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
{
    [DelimitedRecord("\t")]
    [IgnoreEmptyLines()]
    [IgnoreFirst()]
    public class ImportQuestionModel
    {
        /// <summary>Japanese level</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string level { get; set; }

        /// <summary>Chapter</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string chapter { get; set; }

        /// <summary>Part</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string part { get; set; }

        /// <summary>Part Description</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string part_description { get; set; }

        /// <summary>Question</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string question { get; set; }

        /// <summary>Question Description</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string question_description { get; set; }

        /// <summary>Option A</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string option_A { get; set; }

        /// <summary>Option B</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string option_B { get; set; }

        /// <summary>Option C</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string option_C { get; set; }

        /// <summary>Option D</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string option_D { get; set; }

        /// <summary>Answer</summary>
        [FieldQuoted('"', QuoteMode.OptionalForBoth)]
        [FieldConverter(typeof(EmptyStringConverter))]
        public string answer { get; set; }
    }
}
