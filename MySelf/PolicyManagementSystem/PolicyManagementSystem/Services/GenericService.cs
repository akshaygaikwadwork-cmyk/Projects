using PolicyManagementSystem.Repositorys;

namespace PolicyManagementSystem.Services;

public class GenericService <T> : IGenericService<T> where T : class
{
    private readonly IGenericRepository<T> _repoContext;

    public GenericService(IGenericRepository<T> repoContext)
    {
        _repoContext = repoContext;
    }

    public async Task<IEnumerable<T>> GetAllAsync() => await _repoContext.GetAllAsync();

    public async Task<T> GetByIdAsync(int id) => await _repoContext.GetByIdAsync(id);

    public async Task AddAsync(T entity) => await _repoContext.AddAsync(entity);

    public void Update(T entity) => _repoContext.Update(entity);

    public async Task DeleteAsync(int id) => await _repoContext.DeleteAsync(id);

    public async Task SaveAsync() => await _repoContext.SaveAsync();

}
