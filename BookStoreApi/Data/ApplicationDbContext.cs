using BookStoreApi.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace BookStoreApi.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {

    }
}
