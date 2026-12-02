namespace MovieApplication.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        List<T> GetAll();
        void Add(T entity);
    }
}
