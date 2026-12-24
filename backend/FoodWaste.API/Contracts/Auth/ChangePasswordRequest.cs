namespace FoodWaste.API.Contracts.Auth;

public sealed record ChangePasswordRequest(string OldPassword, string NewPassword);
