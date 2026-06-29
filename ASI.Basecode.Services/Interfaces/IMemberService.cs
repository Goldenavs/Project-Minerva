using ASI.Basecode.Services.ServiceModels;

public interface IMemberService
{
    MemberProfileViewModel GetMemberProfile(string userId);

    (bool Success, string Message) UpdatePassword(
        string userId,
        ChangePasswordModel model
    );

    (bool Success, string Message) UpdateProfile(
        string userId,
        UserViewModel model
    );
}