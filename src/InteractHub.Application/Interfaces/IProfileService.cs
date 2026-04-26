using InteractHub.Application.Models.Requests;
using InteractHub.Application.Models.Responses;

namespace InteractHub.Application.Interfaces
{
    public interface IProfileService
    {
        Task<GetProfileRes> GetMyProfile(Guid currentUserId);
        Task<GetProfileRes?> GetProfileByUserId(Guid userId);
        Task<UpdateMyProfileRes> UpdateMyProfile(Guid currentUserId, UpdateMyProfileReq request);
        Task ChangePassword(Guid currentUserId, ChangePasswordReq request);
    }
}
