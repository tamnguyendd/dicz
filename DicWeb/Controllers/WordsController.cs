using DicModels;
using DicModels.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Script.Serialization;

namespace DicWeb.Controllers
{
    public class WordsController : BaseController
    {
        private string API_URL = WebConfigurationManager.AppSettings["webApi"];

        private  string apiAction = WebConfigurationManager.AppSettings["webApi"] + "/api/Words/";

        // GET: Words
        public async Task<ActionResult> Index()
        {
            var model = new WordsModelView();

            if (Session[SessionName.WordsList] == null)
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(API_URL);
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    var result = await client.GetAsync(apiAction + "get");

                    string resultContent = await result.Content.ReadAsStringAsync();

                    var data = JsonConvert.DeserializeObject<ResponseMsg<List<WordsModelObject>>>(resultContent);

                    if (data != null && data.Status == ResponseStatus.OK)
                    {
                        Session[SessionName.WordsList] = data.Data;
                        model.listWords = data.Data;
                    }
                }
            }
            else
            {
                model.listWords = Session[SessionName.WordsList] as List<WordsModelObject>;
            }

            return View(model);
        }

        // POST: Words
        /// <summary>
        /// search word
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Index(WordsModelView model)
        {
            if (!ModelState.IsValid || String.IsNullOrEmpty(model.searchMyWord))
            {
                model.listWords = Session[SessionName.WordsList] as List<WordsModelObject>;
                return View(model);
            }

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(API_URL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var searchModel = new SearchWordModel();
                searchModel.searchMyWord = model.searchMyWord;

                string modelJson = JsonConvert.SerializeObject(searchModel);
                var stringContent = new StringContent(modelJson, UnicodeEncoding.UTF8, "application/json");

                var result = await client.PostAsync(apiAction + "searchword", stringContent);

                string resultContent = await result.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<ResponseMsg<List<WordsModelObject>>>(resultContent);

                if (data != null && data.Status == ResponseStatus.OK)
                {
                    Session[SessionName.WordsList] = data.Data;
                    model.listWords = data.Data;
                }
            }

            return View(model);
        }

        public async Task<ActionResult> Add()
        {
            var model = new WordsModel();
            return View("Word", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> AddOrUpdate(WordsModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Word", model);
            }

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(API_URL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string modelJson = JsonConvert.SerializeObject(model);
                var stringContent = new StringContent(modelJson, UnicodeEncoding.UTF8, "application/json");

                var result = await client.PostAsync(apiAction + "postword", stringContent);

                string resultContent = await result.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<ResponseMsg<List<WordsModelObject>>>(resultContent);

                if (data != null && data.Status == ResponseStatus.OK)
                {
                    Session[SessionName.WordsList] = data.Data;
                }
            }

            return RedirectToAction("Index");
        }

        [Route("Words/Update/{id?}")]
        public async Task<ActionResult> Update(int id)
        {
            var model = new WordsModel();

            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(API_URL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var result = await client.GetAsync(apiAction + "getword?id=" + id);

                string resultContent = await result.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<ResponseMsg<WordsModel>>(resultContent);

                if (data != null && data.Status == ResponseStatus.OK)
                {
                    model = data.Data;
                }
            }

            //GetSingleWord
            return View("Word", model);
        }
    }
}


//#region Invalid data model.
//if (!ModelState.IsValid)
//{
//    errorMessage = "";
//    foreach (var key in ViewData.ModelState.Keys)
//    {
//        foreach (var e in ViewData.ModelState[key].Errors)
//        {
//            errorMessage += e.ErrorMessage + "<br />";
//        }
//    }
//}
//#endregion