using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.City.Dtos
{
    public class DeleteCityRequest
    {
        public List<int> Ids { get; set; } = new();
    }
}
