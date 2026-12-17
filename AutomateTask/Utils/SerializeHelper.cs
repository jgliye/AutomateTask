using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace AutomateTask.Utils;

/// <summary>
/// 统一 JSON 转换与只读文件加载，空值及损坏数据由调用边界校验
/// </summary>
public static class SerializeHelper
{
    private static readonly JsonSerializerOptions defaultOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
        IncludeFields = true
    };

    /// <summary>
    /// 固定共享格式，兼容字段大小写且防止调用方修改全局选项
    /// </summary>
    static SerializeHelper() => defaultOptions.MakeReadOnly(populateMissingResolver: true);

    /// <summary>
    /// 序列化对象，允许通知协议使用 JSON null
    /// </summary>
    public static string Serialize<T>(T value, JsonSerializerOptions? options = null) =>
        JsonSerializer.Serialize(value, options ?? defaultOptions);

    /// <summary>
    /// 从字符串还原对象，保留 JSON 必填字段校验和原始解析异常
    /// </summary>
    public static T? Deserialize<T>(string json, JsonSerializerOptions? options = null) =>
        JsonSerializer.Deserialize<T>(json, options ?? defaultOptions);

    /// <summary>
    /// 从有界 UTF-8 数据还原对象，避免通知读取额外复制为字符串
    /// </summary>
    public static T? Deserialize<T>(ReadOnlySpan<byte> json, JsonSerializerOptions? options = null) =>
        JsonSerializer.Deserialize<T>(json, options ?? defaultOptions);

    /// <summary>
    /// 读取必需文件，空值或损坏时失败
    /// </summary>
    public static T Load<T>(string filePath) => Deserialize<T>(File.ReadAllBytes(filePath))
        ?? throw new InvalidDataException("JSON 文件内容为空");
}
