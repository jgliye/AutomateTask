namespace AutomateTask.Models;

/// <summary>
/// CRM 最近一次实际检查结果，网络异常与登录失效分别显示
/// </summary>
public sealed record CrmSessionStatus
{
    /// <summary>
    /// CRM 会话状态
    /// </summary>
    public string State { get; init; } = null!;

    /// <summary>
    /// 会话检查结果提示
    /// </summary>
    public string Message { get; init; } = null!;

    /// <summary>
    /// 最近一次实际检查的本机时间
    /// </summary>
    public DateTimeOffset? CheckedAt { get; init; }
}
