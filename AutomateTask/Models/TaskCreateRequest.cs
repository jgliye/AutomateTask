using AutomateTask.Enums;

namespace AutomateTask.Models;

/// <summary>
/// 新增任务参数，不允许客户端指定任务标识
/// </summary>
public sealed record TaskCreateRequest
{
    /// <summary>
    /// 新任务名称
    /// </summary>
    public string Name { get; init; } = null!;

    /// <summary>
    /// 新任务类型
    /// </summary>
    public TaskType Type { get; init; }
}
