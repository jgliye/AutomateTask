namespace AutomateTask.Models;

/// <summary>
/// 本人的当前月与当天服务器记录
/// </summary>
public sealed record TimesheetDay
{
    /// <summary>
    /// 已核实的当前 CRM 账号
    /// </summary>
    public string Account { get; init; } = null!;

    /// <summary>
    /// 本人月表对应的员工标识
    /// </summary>
    public string PersonId { get; init; } = null!;

    /// <summary>
    /// 本人当天填报页面的相对地址
    /// </summary>
    public string EditPath { get; init; } = null!;

    /// <summary>
    /// 当天各半小时时间格的项目记录
    /// </summary>
    public string[] Projects { get; init; } = null!;

    /// <summary>
    /// 读取本次记录的源站，保存时必须保持一致
    /// </summary>
    public required Uri CrmOrigin { get; init; }

    /// <summary>
    /// 任意时间格已有数据即跳过整天
    /// </summary>
    public bool HasRecords => Projects.Any(p => p != "-");
}
