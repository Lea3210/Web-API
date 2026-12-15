namespace DTOs
{
    // Returned to the client instead of the User entity, so the password is never sent back.
    public record UserDTO(int Id, string FirstName, string LastName, string Email);
}
