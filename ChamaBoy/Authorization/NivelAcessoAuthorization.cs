using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ChamaBoy.Authorization
{
    public class NivelAcessoAuthorization : AuthorizationHandler<NivelAcesso>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, NivelAcesso requirement)
        {
            var nivelAcessoClaim = context
                .User.FindFirst(claim =>
                claim.Type == ClaimTypes.AuthorizationDecision);

            if (nivelAcessoClaim is null)
                return Task.CompletedTask;

            if (requirement.Acesso == nivelAcessoClaim.Value)
                context.Succeed(requirement);

            return Task.CompletedTask;
        }
    }
}
