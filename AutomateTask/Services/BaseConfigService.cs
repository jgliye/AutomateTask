using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using FreeSql;
using AutomateTask.Enums;
using AutomateTask.Models;
using AutomateTask.Utils;

namespace AutomateTask.Services;

/// <summary>
/// 基础配置存储服务实现
/// </summary>
public sealed class BaseConfigService<T>(ILogger<T> logger, IFreeSql orm)
    : IBaseConfigService<T> where T : class
{
    private static readonly JsonSerializerOptions jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        IncludeFields = true,
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    private readonly string defaultKey = typeof(T).Name;

    /// <summary>
    /// 同步读取指定键，损坏内容交由调用边界处理
    /// </summary>
    public T? GetByKey(string key = "", BaseConfigType type = BaseConfigType.Default)
    {
        var searchKey = string.IsNullOrEmpty(key) ? defaultKey : key;
        var entry = orm.Select<BaseConfigEntry>().Where(item => item.Key == searchKey && item.Type == type).First();
        return entry == null ? null : Deserialize(entry);
    }

    /// <summary>
    /// 按分类逐条反序列化配置，单条损坏时保留异常而不影响其他记录
    /// </summary>
    public IReadOnlyList<ConfigLoadResult<T>> GetList(BaseConfigType type = BaseConfigType.Default)
    {
        var entries = orm.Select<BaseConfigEntry>()
            .Where(entry => entry.Type == type)
            .OrderBy(entry => entry.Id)
            .ToList();
        var results = new List<ConfigLoadResult<T>>(entries.Count);

        foreach (var entry in entries)
        {
            var key = entry.Key ?? entry.Id.ToString();

            try
            {
                results.Add(new ConfigLoadResult<T>(key, Deserialize(entry), null));
            }
            catch (Exception ex)
            {
                results.Add(new ConfigLoadResult<T>(key, null, ex));
            }
        }

        return results;
    }

    /// <summary>
    /// 串行合并最新配置，回调只修改本次操作负责的字段
    /// </summary>
    public T UpdateByKey(string key, Func<T, T> update, BaseConfigType type = BaseConfigType.Default)
    {
        ArgumentNullException.ThrowIfNull(update);
        BaseConfigLock.Semaphore.Wait();

        try
        {
            var entry = orm.Select<BaseConfigEntry>().Where(item => item.Key == key && item.Type == type).First()
                ?? throw new InvalidDataException("配置不存在，请刷新任务列表");
            var current = Deserialize(entry);
            var updated = update(current);
            ArgumentNullException.ThrowIfNull(updated);
            SaveEntry(entry, updated);
            return updated;
        }
        finally
        {
            BaseConfigLock.Semaphore.Release();
        }
    }

    /// <summary>
    /// 串行保存指定键的完整对象
    /// </summary>
    public void SaveByKey(string key, T content, BaseConfigType type = BaseConfigType.Default)
    {
        ArgumentNullException.ThrowIfNull(content);
        BaseConfigLock.Semaphore.Wait();

        try
        {
            var entry = orm.Select<BaseConfigEntry>().Where(item => item.Key == key && item.Type == type).First()
                ?? new BaseConfigEntry { Key = key, Type = type };
            SaveEntry(entry, content);
        }
        finally
        {
            BaseConfigLock.Semaphore.Release();
        }
    }

    /// <summary>
    /// 写入完整内容，调用方已取得通用写入锁
    /// </summary>
    private void SaveEntry(BaseConfigEntry entry, T content)
    {
        entry.Content = SerializeHelper.Serialize(content, jsonOptions);
        entry.UpdateTime = DateTime.Now;
        orm.InsertOrUpdate<BaseConfigEntry>().SetSource(entry).ExecuteAffrows();
    }

    /// <summary>
    /// 反序列化配置内容
    /// </summary>
    private T Deserialize(BaseConfigEntry entity)
    {
        if (string.IsNullOrWhiteSpace(entity.Content))
            throw new InvalidDataException("配置内容为空");

        try
        {
            return SerializeHelper.Deserialize<T>(entity.Content, jsonOptions)
                ?? throw new InvalidDataException("配置内容为空");
        }
        catch (JsonException)
        {
            logger.LogWarning("配置内容 JSON 解析失败：{Key} - {Type} - {Id}", entity.Key, entity.Type, entity.Id);
            throw;
        }
        catch (NotSupportedException)
        {
            logger.LogWarning("配置内容反序列化失败：{Key} - {Type} - {Id}", entity.Key, entity.Type, entity.Id);
            throw;
        }
    }
}

/// <summary>
/// 配置写入共用锁
/// </summary>
internal static class BaseConfigLock
{
    /// <summary>
    /// 不同配置类型共用写入锁
    /// </summary>
    public static readonly SemaphoreSlim Semaphore = new(1, 1);
}
