using FileHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models.ImportFile
{
    //https://stackoverflow.com/questions/54985631/how-can-i-load-a-csv-empty-strings-as-a-null-in-sql-server-while-using-filehelpe
    public class EmptyStringConverter : ConverterBase
    {
        public override object StringToField(string sourceString)
        {
            if (String.IsNullOrWhiteSpace(sourceString))
                return null;
            return sourceString;
        }
    }
}
