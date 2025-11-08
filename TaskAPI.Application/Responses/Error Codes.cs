using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskAPI.Application.Responses
{
    public enum Error_Codes
    {
         Success = 200,
         Created = 201,
         Updated = 202,
         Deleted = 203,

         //for inserting field according to taskitemvalidator
         ValidationError = 400,
         TitleRequired = 401,
         TitleTooLong = 402,
         DescriptionRequired = 403,
         DescriptionTooLong = 404,
         InvalidCreatedAt = 405,
         NotFound = 404,
         InvalidDueDate = 406,


         TimeOut=408,
         ServerError = 500
    }
}
