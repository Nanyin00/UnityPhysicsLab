# Unity 作业

用 Unity 6.3 LTS（6000.3.29f1）打开项目。在 Project 面板进入 `Assets/Scenes`，双击要演示的场景，然后点击顶部的 **Play**。

## 任务一 · 脚本动画

场景文件为 `Task1_ScriptedAnimation.unity`。青色立方体进入播放模式后自动上下浮动并旋转。选中 **Scripted Cube**，可在 Inspector 中查看挂载的 `ScriptedMotion.cs`，并调整振幅、周期和旋转速度。

## 任务二 · 物理交互

场景文件为 `Task2_PhysicsInteraction.unity`。进入播放模式后，小球自动释放，沿斜坡滚下并撞动三个方块。点击 **Replay physics** 可将小球和方块复位并重播。

小球和方块配置了 Rigidbody 和碰撞体，斜坡、跑道和挡板配置了静态碰撞体。橡胶、轨道和方块的物理材质位于 `Assets/Physics`，可在 Inspector 中查看各自的摩擦力和弹性参数。
