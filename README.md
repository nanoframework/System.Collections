[![.NET nanoFramework, supported by the .NET Foundation](https://raw.githubusercontent.com/nanoframework/.github/main/nf-readme-header.png)](https://nanoframework.net/?ref=readme)

# nanoFramework.System.Collections

Use generic and non-generic collections such as `List<T>`, `Dictionary<TKey, TValue>`, `Hashtable`, `Queue` and `Stack` on a .NET nanoFramework device.

[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=nanoframework_lib-nanoFramework.System.Collections&metric=alert_status)](https://sonarcloud.io/dashboard?id=nanoframework_lib-nanoFramework.System.Collections) [![Reliability](https://sonarcloud.io/api/project_badges/measure?project=nanoframework_lib-nanoFramework.System.Collections&metric=reliability_rating)](https://sonarcloud.io/dashboard?id=nanoframework_lib-nanoFramework.System.Collections) [![NuGet downloads](https://img.shields.io/nuget/dt/nanoFramework.System.Collections?label=downloads)](https://www.nuget.org/packages/nanoFramework.System.Collections/) [![Discord](https://img.shields.io/discord/478725473862549535?logo=discord&logoColor=white&label=discord&color=7289DA)](https://discord.gg/gCyBu8T)

**[Documentation](https://docs.nanoframework.net/)** · [Report an issue](https://github.com/nanoframework/Home/issues/new/choose)

## Packages

| Package | What it's for | Stable (main) | Preview (develop) |
|:--|:--|:--|:--|
| [nanoFramework.System.Collections](https://www.nuget.org/packages/nanoFramework.System.Collections/) | Generic and non-generic collections | [![NuGet](https://img.shields.io/nuget/v/nanoFramework.System.Collections?label=)](https://www.nuget.org/packages/nanoFramework.System.Collections/) [![Build](https://dev.azure.com/nanoframework/System.Collections/_apis/build/status/System.Collections?repoName=nanoframework%2FSystem.Collections&branchName=main)](https://dev.azure.com/nanoframework/System.Collections/_build/latest?definitionId=54&repoName=nanoframework%2FSystem.Collections&branchName=main) | [![NuGet](https://img.shields.io/nuget/vpre/nanoFramework.System.Collections?label=&color=orange)](https://www.nuget.org/packages/nanoFramework.System.Collections/absoluteLatest) [![Build Status](https://dev.azure.com/nanoframework/System.Collections/_apis/build/status%2FSystem.Collections?repoName=nanoframework%2FSystem.Collections&branchName=develop)](https://dev.azure.com/nanoframework/System.Collections/_build/latest?definitionId=54&repoName=nanoframework%2FSystem.Collections&branchName=develop) |

## Quick start

```csharp
using System.Collections;
using System.Collections.Generic;

List<string> names = new List<string>();
names.Add("sensor-1");
names.Add("sensor-2");

Dictionary<string, int> readings = new Dictionary<string, int>();
readings["sensor-1"] = 21;

Queue queue = new Queue();
queue.Enqueue("first");
queue.Enqueue("second");
```

## Usage

The package provides `List<T>`, `Dictionary<TKey, TValue>`, the read-only collection interfaces, `Comparer<T>` and `EqualityComparer<T>`, plus the non-generic `Hashtable`, `Queue` and `Stack`.

See the [System.Collections API reference](https://docs.nanoframework.net/api/System.Collections.html) for details.

## Differences from .NET

`Hashtable` compares keys with the runtime's built-in equality (value equality for strings and boxed value types, reference equality for other objects): an `Equals` override on the key type isn't called. Keys with colliding `GetHashCode()` values are supported.

[//]: # (BEGIN nf-footer: managed centrally, do not edit in this repo)
---

## Feedback and support

Ask questions and share what you're building on [Discord](https://discord.gg/gCyBu8T). Report bugs and request features in the [issue tracker](https://github.com/nanoframework/Home/issues/new/choose). For commercial support, talk to one of our [engineering partners](https://nanoframework.net/partner-program/?ref=readme).

## Contributing

Contributions are welcome, including first-timers. Start with the [contributing guide](https://docs.nanoframework.net/content/contributing/index.html). Everyone who has contributed is listed in [CONTRIBUTORS](https://github.com/nanoframework/Home/blob/main/CONTRIBUTORS.md).

## Support the project

.NET nanoFramework is maintained by a small team and its community. If it helps you or your company, please consider [sponsoring the project](https://nanoframework.net/support-nanoframework/?ref=readme).

## License

Licensed under the [MIT license](https://github.com/nanoframework/System.Collections/blob/main/LICENSE.md).

## .NET Foundation and Code of Conduct

This project is supported by the [.NET Foundation](https://dotnetfoundation.org) and follows its [Code of Conduct](https://dotnetfoundation.org/code-of-conduct), based on the Contributor Covenant.

[//]: # (END nf-footer)
