namespace AutomateTask.Models;

/// <summary>
/// 桌面端运行需求与下一条待处理通知
/// </summary>
public sealed record NotificationStatus
{
    /// <summary>
    /// 是否存在需要运行桌面端的已启用任务或当天手动工时结果
    /// </summary>
    public required bool DesktopRequired { get; init; }

    /// <summary>
    /// 当前用户尚未确认的当天通知，没有时为空
    /// </summary>
    public TaskNotification? Notification { get; init; }
}
