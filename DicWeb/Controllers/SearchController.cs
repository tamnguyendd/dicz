using DicModels;
using DicModels.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;

namespace DicWeb.Controllers
{
    public class SearchController : BaseController
    {
        readonly string cookieHistorySearch = CookieName.HISTORY_SEARCH_ONLINE;
        private string API_URL = WebConfigurationManager.AppSettings["webApi"];

        public ActionResult Index(string keySearch)
        {
            SearchWordOnline historySearch = null;
            if (!String.IsNullOrWhiteSpace(keySearch))
            {
                var cookieData = new List<SearchWordOnline>();
                historySearch = this.searchInCookie(keySearch, out cookieData);
            }

            if (historySearch == null)
                historySearch = new SearchWordOnline();

            return View(historySearch);
        }


        // GET: Search
        [HttpPost]
        public async Task<ActionResult> Index(string keySearch, string googleMean)
        {
            string apiAction = API_URL + "/api/Words/";

            var cookieData = new List<SearchWordOnline>();
            var historySearch = this.searchInCookie(keySearch, out cookieData);

            if (historySearch != null)
            {
                return Json(new { hiragana = historySearch.hiragana, dicZData = historySearch.dicZData });
            }

            var hiragana = "";
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(API_URL);
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var searchWordOnline = new SearchWordOnline();
                searchWordOnline.keySearch = keySearch;
                searchWordOnline.googleMean = googleMean;

                string modelJson = JsonConvert.SerializeObject(searchWordOnline);
                var stringContent = new StringContent(modelJson, UnicodeEncoding.UTF8, "application/json");

                var result = await client.PostAsync(apiAction + "onlinesearch", stringContent);

                string resultContent = await result.Content.ReadAsStringAsync();

                var data = JsonConvert.DeserializeObject<ResponseMsg<SearchWordOnline>>(resultContent);

                if (data != null && data.Status == ResponseStatus.OK)
                {
                    hiragana = data.Data.hiragana;

                    if (cookieData == null) cookieData = new List<SearchWordOnline>();

                    cookieData.Add(data.Data);

                    // update cookie
                    Response.Cookies[cookieHistorySearch].Value = HttpUtility.UrlEncode( JsonConvert.SerializeObject(cookieData));

                    return Json(new { hiragana = hiragana, dicZData = data.Data.dicZData });
                }
            }
            return Json(hiragana);
        }

        private SearchWordOnline searchInCookie(string keySearch, out List<SearchWordOnline> cookieData)
        {
            if (Request.Cookies[cookieHistorySearch] == null)
            {
                HttpCookie historyCookies = new HttpCookie(cookieHistorySearch);
                historyCookies.Value = null;
                historyCookies.Expires = DateTime.Now.AddDays(7);
                Response.Cookies.Add(historyCookies);
            }

            cookieData = new List<SearchWordOnline>();
            // search in cookie
            if (!String.IsNullOrWhiteSpace(Request.Cookies[cookieHistorySearch].Value))
            {
                var cookieHistory = HttpUtility.UrlDecode(Request.Cookies[cookieHistorySearch].Value);
                cookieData = JsonConvert.DeserializeObject<List<SearchWordOnline>>(cookieHistory);
                if (cookieData != null)
                {
                    var historySearch = cookieData.FirstOrDefault(h => h.keySearch == keySearch);

                    if (historySearch != null){
                        // update lastest seach history
                        cookieData.Remove(historySearch);
                        cookieData.Add(historySearch);
                        Response.Cookies[cookieHistorySearch].Value = HttpUtility.UrlEncode(JsonConvert.SerializeObject(cookieData));

                        return historySearch;
                    }
                }

            }
            return null;
        }
    }
}