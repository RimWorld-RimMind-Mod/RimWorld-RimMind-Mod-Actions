# AGENTS.md — RimMind-Actions

组合工具（Composite ToolCall）编排层。将 `RimMind-Core` 原子机制与安全 Verse 操作封装为 12 个自描述的高层组合工具并注册到 Core `ToolRegistry`。

## Upward workspace & decision gate

- **跨仓/集成/发布前先向上核销父仓规则**：目录级规则加载止步于当前 `.git` 边界。执行跨模组集成、构建、契约调整或发布前，先运行 `git rev-parse --show-superproject-working-tree` 定位父仓根目录，并读取父仓的 `AGENTS.md` 与唯一决策总账 `docs/README.md`（若独立克隆且该命令返回空，则本文件即权威入口，本地编译/测试需将 `RimMind-Core` 置于相邻同级目录）。

## Start here

- 入口与发现：`Source/RimMindActionsMod.cs`、`Source/Actions/CompositeToolRegistrar.cs`
- 基类与适配：`Source/Actions/CompositeToolCallBase.cs`（`ActionsOwnerModId = "RimMindActions"`）、`Source/Actions/ActionsToolArgumentAdapter.cs`
- 权限与资源底线：`Source/Policies/ActionPermissionGuard.cs`、`Source/Policies/ResourceSafetyGuard.cs`、`Source/Policies/ResourceSafetyPolicy.cs`
- 空间规划与渲染：`Source/Spatial/ColonySpatialClusterSolver.cs`、`Source/Spatial/SpatialVisualMapRenderer.cs`、`Source/Spatial/VisualCandidateCache.cs`

## Structure

```text
Source/
├── Actions/   CompositeToolCallBase、12 个 canonical actions_* 组合工具、参数适配器与施工租约
├── Policies/  权限守卫、可建目录策略与资源保底策略（available >= MinReserve + required）
├── Spatial/   地图快照、空间聚类选址与 Set-of-Mark 视觉/ASCII 渲染
└── Debug/     游戏内组合工具行为自测套件
```

Target: RimWorld 1.6 (`net48`) / 1.7 (`net10.0`)，语言版本与可空配置继承根 `Directory.Build.props`（C# 10.0, Nullable enable）。

## Canonical tools (12)

- **Emergency & Survival**：`actions_stabilize_rest`、`actions_emergency_flee`、`actions_eat_and_recreation`、`actions_triage_patient`、`actions_manage_equipment`
- **Construction & Spatial Query**：`actions_place_blueprint`、`actions_plan_room_project`、`actions_query_buildable_structures`、`actions_inspect_map_view`
- **Production, Zones & Resources**：`actions_designate_resources`、`actions_add_worktable_bill`、`actions_manage_zone`

## Local invariants

- 全部组合工具主 ID 统一使用 wire-safe `actions_*` 命名（历史 `actions.*` 仅作别名保留），通过 `CompositeToolRegistrar` 自动发现，禁止硬编码注册。
- 消耗后资源保底不变量：`ResourceSafetyPolicy.EvaluateMaterialRequirements` 校验 `available >= MinReserve + required`（`MinWoodReserve = 80`、`MinSteelReserve = 50`、`MaxConcurrentBlueprints = 2`），确保施工后不击穿生存底线。
- 跨地图执行者与权限：通过 `ActionPermissionGuard.ResolveActorAndMap` 与 `GuardColonistTarget` 校验活跃在图殖民者与自治域权限；仅采信 `ToolCallArgs.IsPlayerApproved`，忽略参数 JSON 中的自报审批字段。
- 仅依赖 Core 公共边界（`RimMind.Presentation.Api`、`RimMind.Application`、`RimMind.Domain`），禁止引用 `RimMind.Infrastructure.*`、禁止硬改玩家工作优先级或解禁物品、禁止吞掉 `OperationCanceledException`。
- 翻译键前缀 `RimMind.Actions.*`；Harmony ID `mcocdaa.RimMindActions`（继承自 `RimMindSubmodBase`）。

## Smallest useful verification

```bash
dotnet test Tests/RimMindActions.Tests.csproj -c Release -m:2 /p:BuildInParallel=false
dotnet build Source/RimMindActions.csproj -c Release -m:2 /p:BuildInParallel=false
```
