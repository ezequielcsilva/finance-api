using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Finance.Common.Presentation.Endpoints;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}
