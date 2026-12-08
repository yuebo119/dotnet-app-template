# TemplateProject

一句话说明这个服务做什么、谁在用。

## 运行

```bash
dotnet run --project src/TemplateProject
```

默认监听 `http://localhost:5000`，健康检查 `GET /health` 返回 `{"status":"ok"}`。

## 构建与测试

```bash
dotnet build -c Release -warnaserror
dotnet run --project test/TemplateProject.Tests -c Release
```

要求 .NET SDK 11.0.100 或同 feature band 的补丁版（见 `global.json`）。

## 项目规范

- 提交与发布：`docs/项目规范.md`
- 部署：`docs/部署说明.md`
- 变更日志：`CHANGELOG.md`

## 许可

Apache-2.0，见 `LICENSE`。
