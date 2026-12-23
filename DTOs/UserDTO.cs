namespace DTOs
{
    // Returned to the client instead of the User entity, so the password is never sent back.
    //The DTOs have no validation attributes: adding [Required], [StringLength], [Range] or [EmailAddress] where they fit is recommended
    public record UserDTO(int Id, string FirstName, string LastName, string Email);
}
