using Microsoft.AspNetCore.Identity;
namespace Souq.Domain.Entites;

public class ApplicationUser : IdentityUser
{
    public ApplicationUser()
    {
        Id = Guid.CreateVersion7().ToString();
    }
    public string FullName { get; set; } = string.Empty;
    
    public Address Address { get; set; } = null !;
    public string CreatedById { get; set; }  = string.Empty;
    public string? UpdatedById { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? LastUpdatedOn { get; set; }
}
