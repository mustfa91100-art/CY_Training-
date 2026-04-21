using Microsoft.AspNetCore.Identity;
namespace CY_Training.Models
{
    
        
        public class Users : IdentityUser
        {
        
            public string FullName { get; set; }
        
        }
    
}

