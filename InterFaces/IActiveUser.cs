using Book.Models;
using Microsoft.AspNetCore.Http;


namespace Book.Interfaces
{
    public interface IActiveUser
    {
        User? ActiveUser { get; }
    }
}