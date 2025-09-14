using FypDotNet.AddModels.AddEntites;
using FypDotNet.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FypDotNet.Models
{
    public class UserSessionCreation 
    {
        private readonly ApplicationDbContext _context;
            public UserSessionCreation(ApplicationDbContext context)
            {
                _context = context;
            }

            /// create a shopping session for a user
            public async Task<ShoppingSession> CreateSessionAsync(int userId)
            { 
                // Create a new session if none exists
                var newSession = new ShoppingSession
                {
                    StartTime = DateTime.UtcNow,
                    EndTime = DateTime.UtcNow.AddHours(1), // Example: session lasts 1 hour
                    TotalAmount = 0,
                    Status = "Active",
                    UserId = userId,
                };

            _context.ShoppingSessions.Add(newSession);
            await _context.SaveChangesAsync();

            return newSession;
            }

    }
}
