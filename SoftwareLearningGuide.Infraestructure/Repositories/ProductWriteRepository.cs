using SoftwareLearningGuide.Application.Command.Ports;
using SoftwareLearningGuide.Core.Business.Entities;
using SoftwareLearningGuide.Core.Business.ValueObjects;
using SoftwareLearningGuide.Infraestructure.Data.Context;

namespace SoftwareLearningGuide.Infraestructure.Data.Repositories;




public sealed class ProductWriteRepository : BaseRepository<Product, ProductId, Guid>, IProductWriteRepository {
    public ProductWriteRepository(ApplicationDbContext context)
        : base(context, guid => ProductId.From(guid).Value) {
    }
}
