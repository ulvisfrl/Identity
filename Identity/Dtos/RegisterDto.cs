namespace Identity.Dtos
{
    public sealed record RegisterDto(
        string Email,
        string UserName,
        string FirsName,
        string LastName,
        string Password);
}
