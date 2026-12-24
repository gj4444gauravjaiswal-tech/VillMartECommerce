using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Common.Models
{
    public sealed record PushNotification(string Title,string Body,IReadOnlyDictionary<string, string>? Data = null);
}
