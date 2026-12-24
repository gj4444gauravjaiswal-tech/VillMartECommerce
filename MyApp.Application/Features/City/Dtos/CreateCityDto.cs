using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.City.Dtos
{
    public class CreateCityDto
    {
        public string CityName { get; set; }
        public int StateId { get; set; }
    }
}
