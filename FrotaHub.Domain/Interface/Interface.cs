namespace FrotaHub.Domain.Interface;
public interface Interface<T>
{
    Task<IEnumerable<T>> BuscarTodosAsync(int page, int pageSize);
    Task<T?> BuscarAsync(int id);
    Task<T> AdicionarAsync(T entity);
    Task AtualizarAsync(T entity);
    Task ApagarAsync(T entity);
}
