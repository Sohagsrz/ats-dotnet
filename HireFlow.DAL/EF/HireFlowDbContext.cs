using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF;

public class HireFlowDbContext : DbContext
{
    public HireFlowDbContext(
        DbContextOptions<HireFlowDbContext> options)
        : base(options)
    {
    }
}