namespace AuthService.Domain.Interfaces
{
    public interface IDatabaseSeeder
    {
        Task<string> SeedAsync();
    }
}
