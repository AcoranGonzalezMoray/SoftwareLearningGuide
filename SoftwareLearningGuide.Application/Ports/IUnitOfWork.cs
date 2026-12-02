namespace SoftwareLearningGuide.Application.Command.Ports;






public interface IUnitOfWork {






    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
