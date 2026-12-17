namespace AutomateTask.Models;

/// <summary>
/// 将会话与协议、域名和端口绑定，避免更换站点时串用会话
/// </summary>
internal sealed record StoredSession
{
    /// <summary>
    /// 会话所属的完整 CRM 源站
    /// </summary>
    public string Origin { get; init; } = null!;

    /// <summary>
    /// 加密保存的 CRM Cookie 集合
    /// </summary>
    public List<StoredCookie> Cookies { get; init; } = null!;
}

/// <summary>
/// 保险箱中的 Cookie 字段
/// </summary>
internal sealed record StoredCookie
{
    /// <summary>
    /// Cookie 名称
    /// </summary>
    public string Name { get; init; } = null!;

    /// <summary>
    /// Cookie 值
    /// </summary>
    public string Value { get; init; } = null!;

    /// <summary>
    /// Cookie 所属域名
    /// </summary>
    public string Domain { get; init; } = null!;

    /// <summary>
    /// Cookie 作用路径
    /// </summary>
    public string Path { get; init; } = null!;

    /// <summary>
    /// Cookie 过期时间
    /// </summary>
    public DateTime Expires { get; init; }
}
