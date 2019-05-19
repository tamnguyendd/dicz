using DicModels;
using DicModels.Models;
using Dictionary.Entities;
using Dictionary.Repositories;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Web.Http;
using System.Xml;

namespace Dictionary.Controllers
{
    [RoutePrefix("api/Words")]
    public class WordsController : BaseApiController
    {
        private readonly WordRepository wordRepository = new WordRepository();

        [HttpPost]
        [Route("onlinesearch")]
        public async Task<ResponseMsg<SearchWordOnline>> OnlineSeach(SearchWordOnline workOnline)
        {
            this._log.Debug("onlinesearch: " + JsonConvert.SerializeObject(workOnline));

            var response = new ResponseMsg<SearchWordOnline>();

            var rs = await YahooApi.Seach(workOnline);
            if (rs != null)
            {
                rs.dicZData = wordRepository.Search(new SearchWordModel() { searchMyWord = rs.hiragana });
                response.Data = rs;
            }
            else
            {
                response.Data = workOnline;
            }

            response.Status = ResponseStatus.OK;
            return response;
        }

        [Route("get")]
        public async Task<ResponseMsg<List<WordsModelObject>>> Get()
        {
            var response = new ResponseMsg<List<WordsModelObject>>();
            try
            {
                using (var ctx = new DicZEntities())
                {
                    // return list words
                    var listWords = ctx.Words.AsNoTracking().Where(w => w.delFlg == false)
                    .Select(w => new WordsModelObject()
                    {
                        id = w.id,
                        name = w.name,
                        mean = w.mean,
                        userId = w.userId,
                        insertDate = w.insertDate,
                        updateDate = w.updateDate,
                        delFlg = w.delFlg
                    }).OrderByDescending(w => w.insertDate).ToList();

                    response.Data = listWords;
                }
            }
            catch (Exception ex)
            {
                this._log.Error(ex.Message);
            }

            response.Status = ResponseStatus.OK;
            return response;
        }

        [HttpPost]
        [Route("searchword")]
        public async Task<ResponseMsg<List<WordsModelObject>>> Search(SearchWordModel searchObj)
        {
            var response = new ResponseMsg<List<WordsModelObject>>();
            try
            {
                response.Data = this.wordRepository.Search(searchObj);
            }
            catch (Exception ex)
            {
                this._log.Error(ex.Message);
                response.Status = ResponseStatus.ERROR;
                response.Message = ex.Message;
            }

            response.Status = ResponseStatus.OK;
            return response;
        }

        [Route("getword")]
        public async Task<ResponseMsg<WordsModel>> GetWord(int id)
        {
            var response = new ResponseMsg<WordsModel>();
            try
            {
                using (var ctx = new DicZEntities())
                {
                    // return list words
                    var word = ctx.Words.AsNoTracking().Single(w => w.id == id);
                    if (word != null)
                    {
                        response.Data = new WordsModel();
                        response.Data.id = word.id;
                        response.Data.name = word.name;
                        response.Data.mean = word.mean;
                        response.Data.isPrivate = word.isPrivate;
                    }
                    else
                    {
                        response.Status = ResponseStatus.NOTFOUND;
                    }
                }
            }
            catch (Exception ex)
            {
                this._log.Error(ex.Message);
                response.Status = ResponseStatus.ERROR;
                response.Message = ex.Message;
            }

            response.Status = ResponseStatus.OK;
            return response;
        }

        [HttpPost]
        [Route("postword")]
        public async Task<ResponseMsg<List<WordsModelObject>>> PostWord(WordsModel word)
        {
            var response = new ResponseMsg<List<WordsModelObject>>();
            try
            {
                using (var ctx = new DicZEntities())
                {
                    Words wordObj = null;
                    #region Add or Update
                    if (word.id > 0)
                    {
                        //update
                        wordObj = ctx.Words.Single(w => w.id == word.id);
                        if (wordObj != null)
                        {
                            wordObj.name = word.name;
                            wordObj.mean = word.mean;
                            wordObj.isPrivate = word.isPrivate;
                            wordObj.updateDate = DateTime.Now;
                            wordObj.userId = 1;
                        }
                    }
                    else
                    {
                        wordObj = new Words()
                        {
                            name = word.name,
                            mean = word.mean,
                            isPrivate = word.isPrivate,
                            insertDate = DateTime.Now,
                            userId = 1,
                            delFlg = false
                        };
                        // insert
                        ctx.Words.Add(wordObj);
                    }

                    // save change database.
                    await ctx.SaveChangesAsync();

                    #endregion

                    // return list words
                    var listWords = ctx.Words.AsNoTracking().Where(w => w.delFlg == false)
                    .Select(w => new WordsModelObject()
                    {
                        id = w.id,
                        name = w.name,
                        mean = w.mean,
                        userId = w.userId,
                        insertDate = w.insertDate,
                        updateDate = w.updateDate,
                        delFlg = w.delFlg
                    }).OrderByDescending(w => w.insertDate).ToList();

                    response.Data = listWords;

                    // QueueBackgroundWorkItem
                    HostingEnvironment.QueueBackgroundWorkItem(cancellationToken => 
                        new BackgroundWorker().ConvertToHiraRomaji(wordObj, cancellationToken));
                }
            }
            catch (Exception ex)
            {
                this._log.Error(ex.Message);
                response.Status = ResponseStatus.ERROR;
                response.Message = ex.Message;
            }

            response.Status = ResponseStatus.OK;
            return response;
        }
    }
}
