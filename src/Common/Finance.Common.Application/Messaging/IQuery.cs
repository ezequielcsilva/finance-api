using Finance.Common.Domain;
using MediatR;

namespace Finance.Common.Application.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
