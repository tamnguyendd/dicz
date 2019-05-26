using DicModels;
using DicModels.Models;
using Dictionary.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
        public JsonResult UploadFile(ImportQuestionViewModel model)
        {
            try
            {
                string errorMessage = null;
                if (Request.IsAjaxRequest())
                {
                    // ModelState Validate
                    errorMessage = this.ValidateModelState();

                    if (!String.IsNullOrWhiteSpace(errorMessage))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = errorMessage });
                    }

                    // validate file.
                    //https://coderwall.com/p/d1g2uq/problems-with-posted-filename-on-ie
                    if ((model.fileUpload == null) || String.IsNullOrEmpty(Path.GetFileName(model.fileUpload.FileName)))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.PleaseChooseExcelFile });
                    }

                    if (model.fileUpload.ContentLength == 0)
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.FileIsEmpty });
                    }

                    string extension = Path.GetExtension(Path.GetFileName(model.fileUpload.FileName));
                    if (String.IsNullOrWhiteSpace(extension) ||
                        (!String.IsNullOrWhiteSpace(extension) && extension.ToLower() != ".xlxs"))
                    {
                        return Json(new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.PleaseChooseExcelFile });
                    }

                    return Json(new JsonResponse() { code = JsonReturnCode.Success});
                }
                else
                {
                   return Json( new JsonResponse() { code = JsonReturnCode.Failure, message = ErrorMsg.IsNotAjaxRequest });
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