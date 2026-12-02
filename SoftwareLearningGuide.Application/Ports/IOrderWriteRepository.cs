using SoftwareLearningGuide.Core.Business.Aggregates;

namespace SoftwareLearningGuide.Application.Command.Ports;





public interface IOrderWriteRepository : IBaseRepository<Order, Guid> {
}
