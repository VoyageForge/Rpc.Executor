# VoyageForge RPC Executor

Unity 2022.3 本地 Controller 执行包：`com.voyageforge.rpc-executor`。

## 独立 C# 项目

[VoyageForge.Rpc.Executor.csproj](DotNet~/VoyageForge.Rpc.Executor.csproj) 面向 .NET Standard 2.1，直接编译与 Unity 共用的 Runtime 源码。通过 Git 检出后即可用 `ProjectReference` 引用。需要网络调用时，将 `Rpc.Transport` 与 `Rpc.Executor` 并列检出，在 .NET 10 应用中导入 Transport 的 `DotNet~/VoyageForge.Rpc.Transport.targets` 即可。

## 本地执行核心

`VoyageForge.Rpc.Executor` 运行时程序集可独立使用。业务 Controller 继承 ControllerBase；注册工厂后，`executor.Local<MyController>()` 返回工厂创建的实例。RPC 相关基类和特性位于 VoyageForge.Rpc.Transport。下述 Session 示例需同时安装 Transport。

在 0.6.0 中，Console 和 Transport 分别依赖 Executor。每次调用 `Local<T>()` 都会执行对应的工厂。若要共享状态，可让工厂返回同一个实例。

```csharp
var executor = new LocalExecutor();
executor.Register(() => new MyController());
MyController controller = executor.Local<MyController>();
```

## Samples

`Samples~/Session` 演示调用方契约、Session API 注入、本地 Controller、DTO 自动生成和 Blackboard。Caller 和 Receiver 可分属不同程序集，两者都引用定义接口的共享程序集。
