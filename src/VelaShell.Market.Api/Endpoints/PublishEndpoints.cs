using System.Security.Claims;
using VelaShell.Market.Api.Options;
using VelaShell.Market.Api.Services.ApiKeys;
using VelaShell.Market.Domain;

namespace VelaShell.Market.Api.Endpoints;

/// <summary>
/// 面向自动化发布的 <c>/api/publish/*</c> 端点组。
/// 只挂 <see cref="MarketPolicies.ApiKey" /> 认证方案,用户令牌与 GitHub OIDC 令牌一律 401。
/// </summary>
public static class PublishEndpoints
{
    /// <summary>挂载 <c>/api/publish/*</c> 端点(仅在 API 密钥功能启用时调用)。</summary>
    public static void MapPublishEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/publish")
                                     .RequireAuthorization(MarketPolicies.ApiKey)
                                     .RequireRateLimiting(ApiKeyRateLimit.PolicyName)
                                     .WithTags("Publish");

        group.MapGet("/whoami", WhoAmI).WithSummary("查看当前 API 密钥的标识、名称、范围、权限与到期时间。");
    }

    private static IResult WhoAmI(ClaimsPrincipal user)
    {
        ApiKeyGrant? grant = ApiKeyGrant.From(user);
        if (grant is null)
        {
            return Results.Json(new { error = "无法识别 API 密钥授权信息。", code = "missing_permission" },
                statusCode: StatusCodes.Status403Forbidden);
        }
        if (!ApiKeyPermissions.Allows(grant.Permissions, ApiKeyPermission.Read))
        {
            return Results.Json(new { error = "当前 API 密钥缺少 read 权限。", code = "missing_permission" },
                statusCode: StatusCodes.Status403Forbidden);
        }
        return Results.Ok(new
        {
            keyId = grant.KeyId,
            name = grant.Name,
            patterns = grant.Patterns,
            permissions = grant.Permissions,
            expiresAt = grant.ExpiresAtUtc
        });
    }
}
