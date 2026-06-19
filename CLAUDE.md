# CLAUDE.md

本文件是《飞行梦想家》Unity 项目的后续开发约束。所有开发工作都必须先阅读并遵守本文件，以及根目录 `AGENTS.md` 中的规则。

## 项目目标

- 游戏名称：《飞行梦想家》
- 游戏类型：2D 休闲垂直飞行 + 放置模拟经营（Idle Tycoon）。
- 目标平台：优先保证 WebGL 可运行，同时为后续 iOS 打包保留兼容性。
- 视觉方向：2D 卡通、迈阿密海滨、夕阳、citypop 氛围。
- 核心循环：飞行 -> 收集星星 -> 结算 -> 建造/升级 -> 资源产出 -> 强化 -> 再次飞行。
- 核心资源：
  - Stars / 星星：飞行拾取获得，用于建造和升级建筑。
  - Coins / 金币：银行挂机产出，用于服装商店。
  - IronOre / 铁矿石：工厂挂机产出，用于发射器强化。
  - Crystals / 水晶：学校挂机产出，用于飞行道具。
- 长线目标：玩家通过飞得更高、收集更多星星、建设并升级海岸线建筑，逐步强化角色、道具和发射器。

## 技术栈

- Unity 版本：2022.3.62f2c1。
- 项目类型：Unity 2D。
- UI：Unity UGUI + TextMeshPro。
- 输入：首版优先使用鼠标/触摸拖拽，必要时补充键盘 A/D；避免依赖 WebGL/iOS 不稳定的输入方案。
- 动画：优先使用 Animator、Tween/协程、材质 UV 滚动或低成本序列帧；WebGL 中避免复杂 Shader、过量粒子和高频 Instantiate/Destroy。
- 物理：只在必要时使用 Physics2D；简单碰撞和触发优先保持清晰、低成本。
- 存档：后续如需本地存档，优先使用简单 JSON 或 PlayerPrefs，必须兼容 WebGL。
- 禁止默认引入大型第三方框架；新增依赖前必须先说明原因、体积影响和 WebGL/iOS 兼容性。

## 场景结构

当前工程只有 `Assets/Scenes/SampleScene.unity`。后续开发可以逐步整理，但每次只做一个小功能。

建议场景/页面结构：

- `Home` / 主界面：海滨背景、角色 idle、顶部 HUD、底部 Shop / Flight / Build 入口。
- `Flight` / 飞行界面：包含 Pre-Launch、In-Flight、End 三个状态。
- `Build` / 建造界面：海岸线地图、地块网格、建筑、顶部 HUD、建造/升级弹窗。
- `Shop` / 商店界面：服装、道具、发射器三类 Tab，商品列表，商品详情，购买反馈。

实现方式约束：

- 首版可以用一个 Unity Scene + 多个 Page Panel 实现整页切换，降低复杂度。
- 如果拆成多个 Scene，必须明确 Scene 加载/卸载流程，并保证 WebGL 加载稳定。
- 页面切换优先使用 0.3s 到 0.5s 的硬切或轻量过渡，不做复杂转场。
- 飞行状态必须使用明确状态机：`PreLaunch`、`InFlight`、`End`。

## 核心玩法规则

飞行规则：

- 玩家从发射器起飞，初始力度由发射器等级决定。
- 飞行中角色向上移动，背景、道具和障碍向下滚动。
- 玩家通过左右滑动、鼠标拖拽或 A/D 控制角色水平移动。
- 屏幕左右使用空气墙限制，不做复杂环绕。
- 精力随时间消耗；精力为 0 时自动打开降落伞并进入结束流程。
- 高度必须显示，单位使用 km，用于目标感和后续天空分层。
- 星星触碰收集，是本局带回的核心货币。
- 火箭类道具：短时间冲刺、无敌、快速上升，并恢复少量精力。
- 气球类道具：恢复精力，恢复量高于火箭。
- 老鹰障碍：碰撞后大幅扣精力，并给轻微击退。
- 云朵障碍：碰撞后增加精力消耗或制造减速/模糊反馈。

建造规则：

- 星星是建造和升级建筑的唯一基础货币。
- 地图上半部分为海面氛围区，不可建造；下半部分为陆地建造区。
- 地块首版可以默认不可见，点击空地时高亮；建造模式下可淡显所有可建造地块。
- 点击空地 -> 高亮格子 -> 打开建造弹窗 -> 选择建筑 -> 确认 -> 播放建造动画 -> 生成建筑。
- 点击已有建筑 -> 打开建筑信息面板 -> 显示名称、等级、当前产出、升级消耗 -> 可升级。
- 四类建筑：
  - Bank / 银行：产出金币。
  - Factory / 工厂：产出铁矿石。
  - School / 学校：产出水晶。
  - Building / 高楼：补充自定义海岸线视觉。
- 首版资源收取优先使用自动收取；后期可以加入点击收取作为进阶玩法。

商店规则：

- 商店分为 `Costume`、`Item`、`Launcher` 三类。
- 商品界面包含分类 Tab、上方选中商品详情、下方商品网格。
- 服装主要改变角色外观，首版可不提供数值加成。
- 道具用于飞行强化，例如气球和火箭。
- 发射器影响起飞初速度和基础精力上限。
- 购买必须包含资源判断、资源扣除、商品状态更新和失败提示。
- 普通道具可直接购买；高价值发射器建议二次确认。

## UI 命名规范

UI 对象命名使用英文、PascalCase，格式建议：

- 页面根节点：`Page_Home`、`Page_Flight`、`Page_Build`、`Page_Shop`。
- HUD 容器：`HUD_TopBar`、`HUD_ResourceBar`、`HUD_Flight`。
- 按钮：`Btn_Launch`、`Btn_Shop`、`Btn_Build`、`Btn_BackHome`、`Btn_Pause`、`Btn_Confirm`。
- 文本：`Txt_Stars`、`Txt_Coins`、`Txt_IronOre`、`Txt_Crystals`、`Txt_Altitude`、`Txt_Stamina`。
- 图片/Icon：`Img_Avatar`、`Icon_Stars`、`Icon_Coins`、`Icon_IronOre`、`Icon_Crystals`。
- 面板：`Panel_BuildPopup`、`Panel_BuildingInfo`、`Panel_ShopDetail`、`Panel_Result`、`Panel_Pause`。
- 列表/卡片：`List_ShopItems`、`Card_ShopItem`、`Card_BuildingOption`。
- 特效/反馈：`Fx_ButtonGlow`、`Fx_CollectFloatText`、`Fx_BuildComplete`、`Fx_Upgrade`。

UI 交互状态统一使用：

- `Normal`
- `Hover`
- `Pressed`
- `Selected`
- `Disabled`

UI 设计约束：

- 顶部 HUD 在主界面、建造界面、商店界面复用：头像 + 星星 + 金币 + 水晶 + 铁矿石。
- 飞行界面必须包含：星星计数、精力条、高度显示、暂停按钮。
- 资源数字要支持缩写显示，例如 `1.2K`、`3.4M`，尽量不超过 6 个字符。
- 点击资源图标或资源区域时，应弹出资源来源和用途说明。
- 核心按钮需要清晰反馈：呼吸发光、hover 放大、点击缩放、禁用灰色。

## 代码组织规范

代码优先保持简单，适合非程序员维护。不要为了“架构完整”提前引入复杂框架。

建议目录：

- `Assets/Scripts/Core`：游戏状态、存档、全局常量。
- `Assets/Scripts/ResourceSystem`：资源数据、资源增减、格式化显示。
- `Assets/Scripts/UI`：页面切换、HUD、弹窗、按钮逻辑。
- `Assets/Scripts/Flight`：飞行状态机、角色控制、精力、高度、收集、障碍、道具。
- `Assets/Scripts/Build`：地块、建筑、建造、升级、产出。
- `Assets/Scripts/Shop`：商品数据、分类、购买、装备。
- `Assets/Prefabs`：可复用 UI、建筑、飞行道具、障碍。
- `Assets/ScriptableObjects`：建筑、商品、道具、发射器等配置数据。
- `Assets/Art`：美术资源。
- `Assets/Audio`：音效和音乐。

代码约束：

- C# 类名、文件名必须一致，使用 PascalCase。
- 私有字段使用 `[SerializeField] private` 暴露给 Inspector，不随意 public。
- 常量和配置优先集中管理，避免魔法数字散落。
- UI 文案可以先写在脚本或 Inspector 中，但需要集中、易找、易改。
- 单个脚本只负责一个清晰职责，避免一个脚本同时管理飞行、资源、商店和建造。
- 每次只实现一个小功能，不做大跨度重构。
- 不要修改与当前任务无关的文件、Prefab、Scene 或 ProjectSettings。
- WebGL 优先：避免线程、平台特有 API、文件系统直接读写、大体积运行时依赖。

## 不允许擅自修改的内容

未经用户明确同意，不要修改：

- `ProjectSettings` 中与平台、画质、输入、包名、构建目标相关的设置。
- `Packages/manifest.json` 和 `packages-lock.json`。
- 现有 Scene 的无关对象、无关层级、无关引用。
- 用户已导入的美术、音频、Prefab、材质和动画资源。
- 资源数值、经济曲线、建筑产出、道具效果、发射器成长规则的核心设计。
- 已有存档格式或玩家数据结构。
- 与当前任务无关的命名、目录迁移或大规模重构。

如果确实需要改动以上内容，必须先说明：

- 为什么必须改。
- 会影响哪些平台和系统。
- 是否有更小的替代方案。

## 每次开发前必须先给计划

每次开始修改前，必须先给出简短计划：

- 本次只实现哪一个小功能。
- 会修改哪些文件或资源。
- 不会修改哪些无关内容。
- 预期如何测试。

修改完成后，必须说明：

- 修改了哪些文件。
- 如何测试。
- 是否存在未测试项或风险。

默认开发顺序建议：

1. 资源系统和 HUD 显示。
2. 主界面 Page 切换。
3. 飞行 PreLaunch -> InFlight -> End 状态机。
4. 左右移动、精力、高度、星星收集。
5. 结算弹窗和星星入账。
6. 建造地块和建筑生成。
7. 建筑自动产出和升级。
8. 商店分类、商品列表和购买逻辑。
