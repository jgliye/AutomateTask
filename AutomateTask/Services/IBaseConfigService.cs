using AutomateTask.Enums;
using AutomateTask.Models;

namespace AutomateTask.Services;

/// <summary>
/// 基础配置存储服务
/// </summary>
public interface IBaseConfigService<T> where T : class
{
    /// <summary>
    /// 同步读取指定键
    /// </summary>
    T? GetByKey(string key = "", BaseConfigType type = BaseConfigType.Default);

    /// <summary>
    /// 按分类逐条读取配置，单条反序列化失败时返回对应异常而非中断列表
    /// </summary>
    IReadOnlyList<ConfigLoadResult<T>> GetList(BaseConfigType type = BaseConfigType.Default);

    /// <summary>
    /// 在同一次写入锁内读取最新配置并更新，防止部分字段相互覆盖
    /// </summary>
    T UpdateByKey(string key, Func<T, T> update, BaseConfigType type = BaseConfigType.Default);

    /// <summary>
    /// 同步保存指定键的完整配置
    /// </summary>
    void SaveByKey(string key, T content, BaseConfigType type = BaseConfigType.Default);
}
