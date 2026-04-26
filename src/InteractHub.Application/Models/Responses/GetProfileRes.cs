using InteractHub.Application.Models.DTOs;

namespace InteractHub.Application.Models.Responses
{
    public class GetProfileRes
    {
        public ProfileDTO Data { get; set; } = new();
    }
}
