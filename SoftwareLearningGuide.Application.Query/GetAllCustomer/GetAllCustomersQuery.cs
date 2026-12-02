using MediatR;
using SoftwareLearningGuide.Core.Business.Exceptions;

namespace SoftwareLearningGuide.Application.Query.GetAllCustomer;




public sealed record GetAllCustomersQuery : IRequest<Result<GetAllCustomersQueryResponse>>;
