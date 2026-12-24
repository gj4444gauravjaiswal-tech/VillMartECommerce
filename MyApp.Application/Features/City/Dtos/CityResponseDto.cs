
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.City.Dtos
{
    public class CityResponseDto
    {
        public int Id { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public string StateName { get; set; }
        public string CountryName { get; set; }
    }
}
