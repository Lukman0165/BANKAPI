using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace BankAPI.Models
{
    public class Response
    {
        public string RequestId => $"{Guid.NewGuid().ToString()}";
        public string ResponseCode { get; set; } = null!;
        public string ResponseMessage { get; set; } = null!;
        public object Data { get; set; } = null!;
    }
}
