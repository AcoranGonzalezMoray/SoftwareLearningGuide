using MediatR;
using SoftwareLearningGuide.Core.Business.Exceptions;

namespace SoftwareLearningGuide.Application.Query.GetCustomer;




public sealed record GetCustomerQuery(Guid CustomerId) : IRequest<Result<GetCustomerQueryResponse>>;
