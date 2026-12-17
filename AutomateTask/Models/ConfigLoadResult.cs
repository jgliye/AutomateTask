namespace AutomateTask.Models;

/// <summary>
/// 单条配置加载结果，用于隔离损坏记录而不中断其他条目
/// </summary>
public sealed record ConfigLoadResult<T>(string Key, T? Value, Exception? Error) where T : class;
