using Microsoft.Extensions.Options;
using VelaShell.Market.Api.Options;

namespace VelaShell.Market.Api.Endpoints;

/// <summary>API 密钥管理端点(用户令牌与审核员吊销)。</summary>
public static class ApiKeyEndpoints
{
    /// <summary>发布上传接口的固定路径,供前端生成示例片段。</summary>
    public const string UploadPath = "/api/publish/uploads";

    /// <summary>
    /// 挂载设置端点。功能关着时它也在:前端靠它决定「我的插件」页要不要露出「API 密钥」按钮。
    /// </summary>
    public static void MapApiKeySettingsEndpoint(this IEndpointRouteBuilder app) =>
        app.MapGet("/api/me/api-keys/settings", Settings)
           .RequireAuthorization()
           .WithTags("ApiKeys")
           .WithSummary("商店是否启用了 API 密钥及其有效期与数量配置。");

    private static IResult Settings(IOptions<ApiKeyOptions> options)
    {
        ApiKeyOptions cfg = options.Value;
        return Results.Ok(new
        {
            enabled = cfg.Enabled,
            maxLifetimeDays = cfg.MaxLifetimeDays,
            defaultLifetimeDays = cfg.DefaultLifetimeDays,
            maxActiveKeys = cfg.MaxActiveKeysPerUser,
            uploadPath = UploadPath
        });
    }
}
