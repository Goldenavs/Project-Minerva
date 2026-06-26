using ASI.Basecode.WebApp.Models;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IMemberService
    {
        /// <summary>
        /// Fetches the profile data required by the Member/Index view.
        /// Includes user details, fine history, and active loan statistics.
        /// </summary>
        /// <param name="userId">The unique GUID of the user.</param>
        /// <returns>A populated MemberProfileViewModel</returns>
        MemberProfileViewModel GetMemberProfile(string userId);
    }
}