namespace Backend.Services;

public class EntityFrameworkService
{
    protected AppDbContext AppDbContext;

    public EntityFrameworkService(AppDbContext appDbContext)
    {
        AppDbContext = appDbContext!;
    }
}