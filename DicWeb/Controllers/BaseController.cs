using DicModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Routing;

namespace DicWeb.Controllers
{
    public class BaseController : Controller
    {
        log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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
    }
}