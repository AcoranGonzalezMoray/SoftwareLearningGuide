using MediatR;
using SoftwareLearningGuide.Core.Business.Exceptions;

namespace SoftwareLearningGuide.Application.Query.GetProduct;





public sealed record GetProductQuery(Guid ProductId) : IRequest<Result<GetProductQueryResponse>>;
