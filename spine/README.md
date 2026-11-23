# spine/ —— 跑步动画示范

这一份是**能力示范**：拿 Spine 官方自带的、已经绑好骨的示例角色，由脚本写入一条跑步循环，
再由我自己写的离线渲染器出图，确认动作成立。全程没有打开 Spine 编辑器点过任何一帧。

## 目录

| 路径 | 是什么 |
| --- | --- |
| `source/spineboy-ess.json` `.atlas` `.png` | Spine 官方示例 spineboy（essential 版），18 根骨、已分槽、原样复制未改 |
| `out/spineboy-run.json` | 我生成的成品：保留原有 6 条动画，新增 `run`（0.6 秒 / 17 帧 / 30fps / 首尾闭合） |
| `preview/run.gif` | 循环播放的预览（Pillow 渲染，24 帧） |
| `preview/run_sheet.png` | 24 帧接触印相，带帧号与地面线，方便逐帧挑毛病 |
| `preview/pose_setup.png` | 绑定姿态（不含动画），用来确认骨架和贴图对得上 |

## 这条跑步怎么算出来的

写成一个相位函数 `p ∈ [0,1)`，每根骨给"相对绑定姿态的增量"，采样 17 个关键帧：

| 部位 | 规则 | 参数 |
| --- | --- | --- |
| 大腿 | 前后反相正弦 | 摆幅 ±32°，整体前收 −6° |
| 小腿 | 腿向前摆时弯膝，落地前蹬直 | 基础 −4°，最大弯 58° |
| 脚踝 | 相位略滞后 | ±12° |
| 手臂 | 与同侧腿反相 | ±30°，前收 −6° |
| 小臂 / 拳 | 跟随摆动 | ±10° / ±6° |
| 躯干 | 前倾 + 两步一次的起伏 | −10° ± 3° |
| 颈 / 头 | 反向补偿，保持视线水平 | −2° / −3° |
| 髋 | 起伏 + 左右微转 | 每步 13px，±4° |

两条命令复现：

```bash
python tools/spine_run.py spine/source/spineboy-ess.json spine/out/spineboy-run.json
python tools/spine_render.py spine/out/spineboy-run.json --atlas spine/source/spineboy.atlas \
  --anim run --frames 24 --fps 30 --bg "235,236,240" --ground \
  --gif spine/preview/run.gif --sheet spine/preview/run_sheet.png
```

## 格式上的三个坑（我踩过了）

1. **骨骼时间轴存的是"相对 setup 的增量"**，不是绝对角度。我第一版按绝对值渲染，角色直接散架；
   改成 `setup + 增量` 后 idle / walk 两条官方动画都能正确还原 —— 这也是渲染器可信的证据。
2. 首尾必须闭合：最后一帧复制第一帧，否则循环接缝处会"抽一下"。脚本里 `samples.append(pose_fn(1.0))` 就是干这个。
3. 曲线只有 `linear` / `stepped` / 贝塞尔四参数数组三种写法，写 `"sine"` 这类名字是无效的（旧脚本里的笔误已修）。

## 要接进游戏，还差什么

- 动画名要对上引擎契约：`idle_loop` / `low_health_loop` 循环，`hurt` / `die` 一次性；
  另外 `CreatureCmd.TriggerAnim` 会按字符串触发 `Idle` / `Hit` / `Cast`，需要同名动画存在。
- 角色骨架要从 Spine 4.2 导出（本机示例是 3.8.55，游戏骨架头是 4.2.43；先用你那个转换工具过一遍）。
- 导出成 `.json` 或 `.skel` 都行，`spine-godot` 的 `SkeletonJson` 认 `.spine-json` / `.spjson`。

## 已知不足（别指望这条能直接进游戏）

- **没有脚部 IK**：支撑脚会有轻微滑步和离地漂移。专业做法是给接触帧解 IK，或手工 K 接触帧。
- **全线性密采样**：动作偏"硬"，缺少手 K 缓动的重量感；想更弹可以加密采样或改贝塞尔。
- 渲染器只支持 region 附件 + 骨骼时间轴，不支持 mesh 变形 / IK / 约束，只用于自查不用于出片。

## 下一步能做什么

1. 你把「祀」的角色骨架绑好、导出 JSON，我用同一套脚本写 idle / hurt / die / cast，你只改参数。
2. 或者先在这条 `run` 上练手：告诉我"摆幅太大 / 起伏太小 / 前倾不够"，我改 `tools/spine_run.py` 顶部的常量重出图。
