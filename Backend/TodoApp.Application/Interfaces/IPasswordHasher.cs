namespace TodoApp.Application.Contracts
{
    public interface IPasswordHasher
    {
        string Hash(string password);
    }
}
