namespace AutomateTask.Models;

/// <summary>
/// 单次 CRM 登录请求，不作持久化
/// </summary>
public sealed record CrmLoginRequest
{
    /// <summary>
    /// 本人员工账号
    /// </summary>
    public string Username { get; init; } = null!;

    /// <summary>
    /// 仅用于本次登录的密码，不作持久化
    /// </summary>
    public string Password { get; init; } = null!;
}
