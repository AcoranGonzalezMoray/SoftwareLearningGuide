using MediatR;
using SoftwareLearningGuide.Core.Business.Exceptions;

namespace SoftwareLearningGuide.Application.Query.GetAllOrders;




public sealed record GetAllOrdersQuery : IRequest<Result<GetAllOrdersQueryResponse>>;
