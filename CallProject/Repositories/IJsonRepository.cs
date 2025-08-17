

namespace CallProject.Repositories
{
    public interface IJsonRepository<T>
    {
        List<T> GetAll();

    }
}
