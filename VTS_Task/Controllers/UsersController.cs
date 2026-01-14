using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using VTS_Task.Attribute;

namespace VTS_Task.Controllers
{
    [CustomAuthorize("Admin")]
    public class UsersController
    {
    }
}