# Scripts

本目录用于存放《飞行梦想家》的游戏逻辑脚本。代码保持简单、职责清晰，方便非程序员通过 Inspector 调整参数。

- `Core`：全局枚举、常量、基础类型。
- `ResourceSystem`：星星、金币、铁矿石、水晶等资源逻辑。
- `UI`：页面切换、HUD、弹窗、按钮反馈。
- `Flight`：飞行状态机、角色控制、精力、高度、收集、障碍和道具。
- `Build`：地块、建筑、建造、升级和挂机产出。
- `Shop`：商品分类、商品详情、购买和装备。

注意：不要随意创建名为 `Resources` 的目录，避免 Unity 将资源强制打入包体，影响 WebGL 体积。

Phase 1 临时测试：进入 Play Mode 后会自动生成顶部资源 HUD。在 Editor 或 Development Build 中，按 `1/2/3/4` 分别增加星星、金币、铁矿石、水晶，按 `Q/W/E/R` 分别扣除对应资源。

Phase 2 临时测试：进入 Play Mode 后会自动生成主界面页面流。点击 Home 底部的 `Shop`、`Flight`、`Build` 按钮应切换到对应占位页面，点击 `Back Home` 应返回主界面。

Phase 3 临时测试：进入 `Flight` 页面后点击 `Launch`，角色方块会保持在屏幕中下方，云层/背景元素向下滚动来表现上升。飞行中按 `A/D` 或左右拖拽可以移动角色，角色会被限制在左右空气墙内；临时飞行 8 秒后进入 `End`，点击 `Retry` 可重新起飞。

Phase 4 临时测试：进入 `Flight` 页面点击 `Launch` 后，顶部会显示精力条、高度和本局星星数。精力会随时间减少，高度会持续增加；黄色星星会从上方落下，左右移动角色碰到星星后本局星星数增加；精力归零后进入 `End`，点击 `Retry` 可重新开始。

Phase 5 临时测试：飞行中会出现红色 `Eagle`、灰色 `Cloud`、橙色 `Rocket`、粉色 `Balloon`。碰到老鹰会扣精力并轻微击退，碰到云会短时间加快精力消耗，碰到火箭会短时间加速/无敌并恢复少量精力，碰到气球会恢复更多精力。

Phase 6 临时测试：精力归零后会弹出 `Flight Result` 结算面板，显示本次高度、本次获得星星和是否新纪录；本局星星会加入顶部总 `Stars`。点击 `Confirm` 返回主界面，点击 `Retry` 重新开始飞行，星星不会重复入账。

Phase 7 临时测试：先通过飞行结算或热键获得 Stars，然后进入 `Build` 页面。点击下方陆地区域的空地块，选择 `Bank / Factory / School / Tower`，点击 `Confirm` 后会消耗 5 Stars 并在地块上生成建筑；Stars 不足时会显示提示。

Phase 8 临时测试：建造 `Bank / Factory / School` 后等待几秒，顶部 `Coins / IronOre / Crystals` 会自动增长。点击已建建筑会打开信息面板，显示等级、产出和升级消耗；点击 `Upgrade` 会消耗 Stars 并提升等级，产出随等级提高。`Tower` 可升级但目前只作为装饰建筑。

Phase 9 临时测试：进入 `Shop` 页面，点击 `Costume / Item / Launcher` Tab 切换商品分类。点击商品卡会刷新上方详情，点击 `Buy` 会扣除对应资源：服装用 Coins，道具用 Crystals，发射器用 IronOre；购买后商品显示 `Owned`，资源不足时显示提示。
Fallback safety: bootstrap scripts no longer stop just because a `MainPageController` or `ResourceHudView` exists. They first try to configure the editable scene hierarchy, then fall back to the old runtime-created UI only when the expected scene objects are missing.
Scene-first initialization: `MainPageBootstrap` now reuses editor-visible `Canvas / MainScreen / FlightScreen / BuildScreen / ShopScreen` when they exist, and `ResourceHudBootstrap` reuses `TopHUD` plus `PopupRoot` before falling back to runtime-created UI. This avoids creating a second Canvas when the editable scene structure is present.
Editable scene structure: `Assets/Editor/EditableSceneStructureBuilder.cs` creates the editor-visible `Canvas`, `TopHUD`, screen roots, popup root, world roots, and art/prefab-ready placeholder slots for SampleScene. Use Unity menu `Flight Dreamer/Build Editable Scene Structure` if the hierarchy is not created automatically after scripts reload.
GM resource test: on non-flight pages, click the avatar once and wait about 0.3 seconds to open settings, or click it three times with each click less than 0.3 seconds apart to open the hidden GM panel without showing settings first. Enter Stars, Coins, Crystals, and Iron values, then tap `Apply` to set the wallet directly.
HUD update test: the top HUD appears only on `Home / Shop / Build` and is hidden on `Flight`. Its order is avatar, Stars, Coins, Crystals, Iron. Tapping the avatar opens local settings, and tapping a resource opens source and level info.
Phase 11 temporary test: during `Flight`, collecting stars or boosters gives the pilot a small positive pulse, hitting eagle/cloud gives a short hit squash and horizontal shake, and status text pops slightly when feedback changes.
Phase 10 temporary test: buy costumes, consumable items, and launchers in `Shop`, then enter `Flight`. Costumes recolor the pilot, launchers increase stamina and speed, and the right-side `Balloon / Rocket / Magnet` buttons consume purchased items during flight.
