using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Domain.Entities
{
    public class CategoryEntity
    {
        public Guid? Id { get; set; }
        public string CategoryName { get; set; }
        public string CategoryImage { get; set; }
    }
}
