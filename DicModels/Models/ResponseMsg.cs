using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
{
    /// <summary>
    /// API response
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ResponseMsg<T>
    {
        public string Status { get; set; }
        public T Data { get; set; }
        public string Message { get; set; }
    }

    /// <summary>
    /// Action return JSON data 
    /// </summary>
    public class JsonResponse
    {
        public int code { get; set; }
        public string message { get; set; }
        public dynamic dataObj { get; set; }
    }

    /// <summary>
    /// Error codes for Json
    /// </summary>
    public class JsonReturnCode
    {
        /// <summary>Success</summary>
        public const int Success = 0;
        /// <summary>Expected Error(Show Error Message)</summary>
        public const int Failure = 1;
        /// <summary>Warning</summary>
        public const int Warning = 99;
    }
}
