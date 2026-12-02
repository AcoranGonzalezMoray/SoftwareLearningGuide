namespace SoftwareLearningGuide.Application.Command.Ports;








public interface IBaseRepository<TEntity, TId> where TEntity : class {
    Task<TEntity?> GetByIdAsync(TId id, CancellationToken cancellationToken = default);
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
}
