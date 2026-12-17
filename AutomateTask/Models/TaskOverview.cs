using AutomateTask.Enums;

namespace AutomateTask.Models;

/// <summary>
/// 列表和编辑页共用的任务状态，不包含 CRM 会话或密码
/// </summary>
public sealed record TaskOverview
{
    /// <summary>
    /// 任务唯一标识
    /// </summary>
    public string Id { get; init; } = null!;

    /// <summary>
    /// 任务名称
    /// </summary>
    public string Name { get; init; } = null!;

    /// <summary>
    /// 任务类型
    /// </summary>
    public TaskType Type { get; init; }

    /// <summary>
    /// 管理页可编辑配置，读取失败时为空
    /// </summary>
    public TaskSchedule? Settings { get; init; }

    /// <summary>
    /// 下次执行或重试的本机时间
    /// </summary>
    public DateTimeOffset? NextRun { get; init; }

    /// <summary>
    /// 最近执行结果或实时提示
    /// </summary>
    public string Result { get; init; } = null!;

    /// <summary>
    /// 当前执行轮数
    /// </summary>
    public int Attempt { get; init; }

    /// <summary>
    /// 当前计划允许的最大执行轮数
    /// </summary>
    public int MaxAttempts { get; init; }

    /// <summary>
    /// 工时任务最近一次 CRM 会话检查结果
    /// </summary>
    public CrmSessionStatus? Crm { get; init; }
}
