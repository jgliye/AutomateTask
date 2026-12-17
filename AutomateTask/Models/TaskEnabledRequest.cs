namespace AutomateTask.Models;

/// <summary>
/// 独立任务开关
/// </summary>
public sealed record TaskEnabledRequest
{
    /// <summary>
    /// 是否启用任务
    /// </summary>
    public bool Enabled { get; init; }
}
