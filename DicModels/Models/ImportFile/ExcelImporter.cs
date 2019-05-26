using FileHelpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models.ImportFile
{
    public class ExcelImporter<T> where T : class
    {
        protected log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private List<T> excelModelList { get; set; }
        private string filePath { get; set; }
        private string fileName { get; set; }

        public ExcelImporter(string _filePath, string _fileName)
        {
            this.filePath = _filePath;
            this.fileName = _fileName;

            this.ReadFile();
        }

        /// <summary>
        /// Read file
        /// </summary>
        /// <returns></returns>
        private void ReadFile()
        {
            string functionName = this.GetType().Name + "." + MethodBase.GetCurrentMethod().Name;

            try
            {
                var engine = new FileHelperEngine<T>();

                // Read data
                this.excelModelList = engine.ReadFileAsList(Path.Combine(this.filePath, this.fileName));

                // failure: in case of 0 record
                if (this.excelModelList == null || !this.excelModelList.Any() || engine.TotalRecords == 0)
                {
                    _log.Debug(functionName + ": Can not read file or file has no record");
                }
            }
            catch (Exception ex)
            {
                _log.Error(functionName + "\n" + ex.Message);
            }
        }

        /// <summary>
        /// Get excel file data( was cast to object model).
        /// </summary>
        /// <returns></returns>
        public List<T> GetExcelModelList()
        {
            return excelModelList;
        }
    }
}
