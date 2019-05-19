using DicModels;
using DicModels.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Xml;

namespace Dictionary
{
    public class YahooApi
    {
        private static string YahooID = WebConfigurationManager.AppSettings["yahooID"];
        private static log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public static async Task<SearchWordOnline> Seach(SearchWordOnline workOnline)
        {
            _log.Debug("onlinesearch: " + JsonConvert.SerializeObject(workOnline));

            string yahooLink = "https://jlp.yahooapis.jp/FuriganaService/V1/furigana?appid=" + YahooID + "&grade=1&sentence=";
            try
            {
                var yahooRequest = yahooLink + workOnline.keySearch;
                using (var yahooClient = new HttpClient())
                {
                    yahooClient.BaseAddress = new Uri(yahooRequest);
                    yahooClient.DefaultRequestHeaders.Clear();
                    yahooClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

                    var result = await yahooClient.GetAsync(yahooRequest);

                    var content = result.Content.ReadAsByteArrayAsync().Result;

                    var ms = new MemoryStream(content);
                    var doc = new XmlDocument();
                    doc.Load(ms);

                    //doc.GetElementsByTagName("Word")[0].ChildNodes.Item(0).InnerXml	"日本"	string
                    //https://jlp.yahooapis.jp/FuriganaService/V1/furigana?appid=dj00aiZpPXRORmtaQ1JudGVoOSZzPWNvbnN1bWVyc2VjcmV0Jng9OTQ-&grade=1&sentence=%E6%97%A5%E6%9C%AC%E3%81%8C%E5%A4%A7%E5%A5%BD%E3%81%8D%E3%81%A7%E3%81%99
                    var hiragana = "";
                    foreach (XmlElement word in doc.GetElementsByTagName("Word"))
                    {
                        if (word.ChildNodes.Count > 1 && !String.IsNullOrWhiteSpace(word.ChildNodes.Item(1).InnerText))
                        {
                            hiragana += word.ChildNodes.Item(1).InnerText;
                        }
                        else
                        {
                            hiragana += word.ChildNodes.Item(0).InnerText;
                        }
                    }
                    workOnline.hiragana = hiragana;
                    return workOnline;
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
                return null;
            }
        }
    }
}