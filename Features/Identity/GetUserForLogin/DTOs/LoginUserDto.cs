using exam_system.Domain.Enums;

namespace exam_system.Features.Identity.GetUserForLogin.DTOs
{
    public  record LoginUserDto(
        Guid Id,                 
        string Email,              
        AccountStatus Status,       
        bool EmailConfirmed,        
        bool LockoutEnabled,        
        DateTimeOffset? LockoutEnd, 
        int AccessFailedCount
        );     
}
