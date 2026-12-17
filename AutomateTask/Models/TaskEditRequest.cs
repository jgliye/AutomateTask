namespace AutomateTask.Models;

/// <summary>
/// 保存任务名称和类型对应的配置，不接受客户端会话或执行状态
/// </summary>
public sealed record TaskEditRequest
{
    /// <summary>
    /// 修改后的任务名称
    /// </summary>
    public string Name { get; init; } = null!;

    /// <summary>
    /// 修改后的执行计划及业务配置
    /// </summary>
    public TaskSchedule Settings { get; init; } = null!;
}
