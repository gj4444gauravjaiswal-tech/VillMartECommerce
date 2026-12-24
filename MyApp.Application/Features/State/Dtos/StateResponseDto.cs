using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.State.Dtos
{
    public class StateResponseDto
    {
        public int Id { get; set; }
        public string St_Name { get; set; }
        public int Con_Id { get; set; }
        public string Con_Name { get; set; }
    }
}
