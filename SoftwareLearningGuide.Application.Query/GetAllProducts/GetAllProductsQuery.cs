using MediatR;
using SoftwareLearningGuide.Core.Business.Exceptions;

namespace SoftwareLearningGuide.Application.Query.GetAllProducts;




public sealed record GetAllProductsQuery : IRequest<Result<GetAllProductsQueryResponse>>;
