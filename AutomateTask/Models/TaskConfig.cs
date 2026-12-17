using System.Text.Json.Serialization;
using AutomateTask.Enums;

namespace AutomateTask.Models;

/// <summary>
/// 每个任务独占一条配置记录，包含设置、加密会话和最近执行状态
/// </summary>
public sealed record TaskConfig
{
    /// <summary>
    /// 任务唯一标识
    /// </summary>
    [JsonRequired]
    public string Id { get; init; } = null!;

    /// <summary>
    /// 任务名称
    /// </summary>
    [JsonRequired]
    public string Name { get; init; } = null!;

    /// <summary>
    /// 任务类型
    /// </summary>
    [JsonRequired]
    public TaskType Type { get; init; }

    /// <summary>
    /// 当前保存的执行计划及业务配置
    /// </summary>
    [JsonRequired]
    public TaskSchedule Settings { get; init; } = null!;

    /// <summary>
    /// 仅工时任务使用的加密 CRM 会话
    /// </summary>
    public string? CrmSession { get; init; }

    /// <summary>
    /// 最近一次执行快照、结果和防重标记
    /// </summary>
    public ExecutionState? LastExecution { get; init; }

    /// <summary>
    /// 验证任务类型及运行快照，损坏状态不得被当作未执行
    /// </summary>
    public void Validate()
    {
        if (!Guid.TryParseExact(Id, "N", out _) || string.IsNullOrWhiteSpace(Name) ||
            Name.Length > 40 || Name.Any(char.IsControl) ||
            (Type == TaskType.WorkHours && Settings is not WorkHoursConfig) ||
            (Type == TaskType.Notification && Settings is not NotificationConfig) ||
            Type is not (TaskType.WorkHours or TaskType.Notification))
            throw new InvalidDataException("任务配置无效");

        if (Settings is WorkHoursConfig workHours)
            workHours.GetTimeSlots();
        else
            ((NotificationConfig)Settings).Validate();

        if (LastExecution is not { } state)
            return;

        if (state.Plan == null || state.Attempts < 0 || state.Attempts > state.Plan.MaxAttempts ||
            (state.Attempts == 0 && (!state.Manual || state.Complete || state.PostAttempted || state.RetryAt == null)) ||
            (state.Manual && Type != TaskType.WorkHours) ||
            (Type == TaskType.WorkHours && (state.Plan is not WorkHoursConfig || state.Notification != null)) ||
            (Type == TaskType.Notification && (state.Plan is not NotificationConfig || state.PostAttempted)) ||
            (state.Notification != null && (state.Notification.TaskId != Id || state.Notification.Date != state.Date)))
            throw new InvalidDataException("任务执行状态无效");

        if (state.Plan is WorkHoursConfig plan)
            plan.GetTimeSlots();
        else
            ((NotificationConfig)state.Plan).Validate();
    }
}
