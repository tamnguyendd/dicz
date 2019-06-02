using DicModels;
using DicModels.Models;
using DicModels.Models.Quesion;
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
    [RoutePrefix("api/QuestionApi")]
    public class QuestionApiController : BaseApiController
    {
        private readonly QuestionRepository _questionRepository = new QuestionRepository();

        [HttpPost]
        [Route("getquestion")]
        public async Task<ResponseMsg<List<QuestionViewModel>>> GetQuestion(QuestionModel model)
        {
            var response = new ResponseMsg<List<QuestionViewModel>>();
            try
            {
                response.Data = this._questionRepository.Get(model);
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
