# VoyageForge RPC Executor

Unity 2022.3 本地 Controller 执行包：`com.voyageforge.rpc-executor`。

## 独立 C# 项目

[VoyageForge.Rpc.Executor.csproj](DotNet~/VoyageForge.Rpc.Executor.csproj) 面向 .NET Standard 2.1，直接编译与 Unity 共用的 Runtime 源码。通过 Git 检出后即可用 `ProjectReference` 引用。需要网络调用时，将 `Rpc.Transport` 与 `Rpc.Executor` 并列检出，在 .NET 10 应用中导入 Transport 的 `DotNet~/VoyageForge.Rpc.Transport.targets` 即可。

## 本地执行核心

`VoyageForge.Rpc.Executor` 运行时程序集可独立使用。业务 Controller 继承 ControllerBase；注册工厂后，`executor.Local<MyController>()` 返回工厂创建的实例。RPC 相关基类和特性位于 VoyageForge.Rpc.Transport。

在 0.6.0 中，Console 和 Transport 分别依赖 Executor。每次调用 `Local<T>()` 都会执行对应的工厂。若要共享状态，可让工厂返回同一个实例。

```csharp
var executor = new LocalExecutor();
executor.Register(() => new MyController());
MyController controller = executor.Local<MyController>();
```

## 运行示例

Unity 中从 Package Manager 导入「本地 Controller 调用」，点击 Play。也可以在仓库根目录执行 `dotnet run --project DotNet~/LocalExecutor`。两种方式共用 [LocalExecutorSample.cs](Samples~/LocalExecutor/LocalExecutorSample.cs)，输出 `你好，VoyageForge`。

本示例只依赖 Executor。原来的网络 Session 示例移到了 Transport 的 `Samples~/BidirectionalSession/DirectAttach`。如果已经把旧版示例导入 Assets，请先备份自行修改的内容，再移除旧副本，避免重复定义。
