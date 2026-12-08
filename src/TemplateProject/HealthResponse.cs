namespace TemplateProject;

/// <summary>健康检查响应体。</summary>
/// <param name="Status">固定为 ok。</param>
internal sealed record HealthResponse(string Status);
