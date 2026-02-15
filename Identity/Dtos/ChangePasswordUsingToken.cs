namespace Identity.Dtos
{
    public sealed record ChangePasswordUsingToken(
        string Email,
        string NewPassword,
        string Token);
}
