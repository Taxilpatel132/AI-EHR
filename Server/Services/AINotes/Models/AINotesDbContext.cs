
using Microsoft.EntityFrameworkCore;

namespace AINotes.Models;

public class AINotesDbContext : DbContext
{
    public AINotesDbContext(DbContextOptions<AINotesDbContext> options)
        : base(options)
    {
    }
}
