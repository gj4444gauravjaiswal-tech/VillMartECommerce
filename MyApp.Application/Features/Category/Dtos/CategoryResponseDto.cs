using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace MyApp.Application.Features.Category.Dtos
{
    public class CategoryResponseDto
    {
        public Guid? Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryImage { get; set; }
        [JsonIgnore]
        public int TotalRecords { get; set; }
    }
}
