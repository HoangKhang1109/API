using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class UpdateMyProfileRes
    {
        public string Message { get; set; } = string.Empty;
        public ProfileDTO Data { get; set; } = new();
    }
}
