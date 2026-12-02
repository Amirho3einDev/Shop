using KShop.Domain.Common;

namespace KShop.Domain.Entities;

public class Customer : BaseEntity
{
	public string FullName { get; set; } 
	public string Email { get; set; } 
	public string Phone { get; set; }  
}
