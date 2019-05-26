using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Dictionary.Controllers
{
    public class BaseController : Controller
    {
        protected log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //protected string API_URL = WebConfigurationManager.AppSettings["webApi"];

        protected override void OnException(ExceptionContext filterContext)
        {
            filterContext.ExceptionHandled = true;

            //Log the error!!
            logger.Error(filterContext.Exception);

            //Redirect or return a view, but not both.
            filterContext.Result = RedirectToAction("ErrorHandler");
        }

        public ActionResult ErrorHandler()
        {
            return View("~/Views/Shared/Error.cshtml");
        }

        /// <summary>
        /// Validate ModelState of submit form.
        /// </summary>
        /// <returns></returns>
        public string ValidateModelState()
        {
            if (!ModelState.IsValid)
            {
                var errorMessage = "";
                foreach (var key in ModelState.Keys)
                {
                    foreach (var e in ModelState[key].Errors)
                    {
                        errorMessage += e.ErrorMessage + "<br />";
                    }
                }
                return errorMessage;
            }
            return null;
        }
    }
}