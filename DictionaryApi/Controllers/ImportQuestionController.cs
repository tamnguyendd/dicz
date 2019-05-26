using DicModels;
using DicModels.Models;
using DicModels.Models.ImportFile;
using Dictionary.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace Dictionary.Controllers
{
    public class ImportQuestionController : BaseController
    {
        // GET: ImportQuestion
        public ActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Upload file
        /// </summary>
        /// <param name="model">View Model</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> UploadFile(ImportQuestionViewModel model)
        {
            try
            {
                string errorMessage = null;
                if (Request.IsAjaxRequest())
                {
                    #region ModelState Validate
                    errorMessage = this.ValidateModelState();

                    if (!String.IsNullOrWhiteSpace(errorMessage))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = errorMessage });
                    }
                    #endregion

                    var originalFileName = Path.GetFileName(model.fileUpload.FileName);

                    #region validate file.
                    //https://coderwall.com/p/d1g2uq/problems-with-posted-filename-on-ie
                    if ((model.fileUpload == null) || String.IsNullOrEmpty(originalFileName))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.PleaseChooseExcelFile });
                    }

                    if (model.fileUpload.ContentLength == 0)
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.FileIsEmpty });
                    }

                    string extension = Path.GetExtension(originalFileName);
                    if (String.IsNullOrWhiteSpace(extension) ||
                        (!String.IsNullOrWhiteSpace(extension) && extension.ToLower() != ".xlsx"))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.PleaseChooseExcelFile });
                    }
                    #endregion

                    // rename file.
                    var dtNow = DateTime.Now;
                    string tempDirName = PathDirectory.GetServerPath(PathDirectory.TEMP_IMPORT);
                    string renameFileUpload = dtNow.ToString(FormatDateTime.YYYYMMDDHHMMSS) + "_" + originalFileName;

                    // Upload file to temporary folder server
                    FileCommon.UploadFileToServer(model.fileUpload, tempDirName, renameFileUpload);

                    // read file and save to database.
                    var import = new ExcelImporter<ImportQuestionModel>(tempDirName, renameFileUpload);
                    if (import.GetExcelModelList() != null && import.GetExcelModelList().Any())
                    {
                        // save to database.
                    }

                    return Json(new JsonResponse() { code = JsonReturnCode.Success });
                }
                else
                {
                    return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.IsNotAjaxRequest });
                }
            }
            catch (Exception ex)
            {
                string functionName = this.GetType().Name + "." + MethodBase.GetCurrentMethod().Name;
                logger.Error(functionName + ": " + ex.Message);
                return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ex.Message });
            }
        }
    }
}