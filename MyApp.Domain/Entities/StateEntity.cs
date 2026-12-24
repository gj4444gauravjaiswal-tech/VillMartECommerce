using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Domain.Entities
{
    public class StateEntity
    {
        public int Id { get; set; }
        public string St_Name { get; set; }
        public int Con_Id { get; set; }
        public CountryEntity? Country { get; set; }
    }
}
