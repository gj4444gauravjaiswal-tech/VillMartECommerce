using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Category.Dtos
{
    public class SaveCategoryDto
    {
        public Guid? Id { get; set; }
        public string CategoryName { get; set; }
    }
}
