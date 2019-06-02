using DicModels;
using DicModels.Models;
using DicModels.Models.Quesion;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace DicWeb.Controllers
{
    public class QuestionController : BaseController
    {
        private string API_URL = WebConfigurationManager.AppSettings["webApi"];
        private string apiAction = WebConfigurationManager.AppSettings["webApi"] + "/api/QuestionApi/";

        public async Task<ActionResult> Chapter()
        {
            var model = new List<ChapterViewModel>();

            //N2
            model.Add(new ChapterViewModel() { level = 2, chapters = 11 });

            return View(model);
        }

        // GET: Question
        public async Task<ActionResult> Index(int level, int chapter)
        {
            using (var client = new HttpClient())
            {
                var model = new List<QuestionViewModel>();

                // client request init
                client.BaseAddress = new Uri(API_URL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                // pass parameter to API
                var questionModel = new QuestionModel();
                questionModel.level = level;
                questionModel.chapter = chapter;
                string modelJson = JsonConvert.SerializeObject(questionModel);
                var stringContent = new StringContent(modelJson, UnicodeEncoding.UTF8, "application/json");

                // post to api
                var result = await client.PostAsync(apiAction + "getquestion", stringContent);

                // receive data from api
                string resultContent = await result.Content.ReadAsStringAsync();

                //  convert json data to Obj
                var data = JsonConvert.DeserializeObject<ResponseMsg<List<QuestionViewModel>>>(resultContent);

                if (data != null && data.Status == ResponseStatus.OK)
                {
                    model = data.Data;
                }

                return View(model);
            }
        }
    }
}