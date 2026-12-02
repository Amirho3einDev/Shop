using KShop.Domain.Common;

namespace KShop.Domain.Entities;

public class User : BaseEntity
{
	public string Email { get;  set; }
	public string PasswordHash { get;  set; } 
	public string Role { get;  set; } 
	public long? CustomerId { get;  set; }
}