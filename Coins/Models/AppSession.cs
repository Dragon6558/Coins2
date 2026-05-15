using System;
using System.Collections.Generic;
using System.Text;

namespace Coins.Models
{
    public static class AppSession
    {
        public static Models.User? CurrentUser { get; set; }
    }
}
