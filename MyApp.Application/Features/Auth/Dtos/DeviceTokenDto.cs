using System;
using System.Collections.Generic;
using System.Text;

namespace MyApp.Application.Features.Auth.Dtos
{
    public sealed class DeviceTokenDto
    {
        public long Id { get; set; }

        public int UserId { get; set; }

        public string FcmToken { get; set; } = string.Empty;

        public string Platform { get; set; } = string.Empty;

        public bool IsActive { get; set; }
    }
}
