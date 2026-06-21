# 学习及说明文档
本文的项目主要是参照https://www.udemy.com/course/2d-rpg-alexdev/ 进行学习。文档内容包括知识点和部分的展现成果。使用的unity版本是2022.3.62f3c1。
## Section 0
### 建议
数据与逻辑分离，表现与行为解耦。即，各个组件负责不同的功能，对于同一个对象，使用父子物体分别负责不同的功能进行分析。
### 知识点
#### · physical material 2d
使用Physics Material 2D来调整2D物理对象在碰撞时产生的摩擦力和弹力。可将该材质赋值给`Collider 2D`或者`Rigidbody 2D`组件。<br>
Use a Physics Material 2D to adjust the friction and bounce that occur between 2D physics objects when they collide. To use your Physics Material 2D, assign it to the Material property of a `Collider 2D` or `Rigidbody 2D` component.
##### 属性 Properties 
| Property | Description |
| :--- | :--- |
| **Friction**|设置此碰撞体的摩擦系数。<br> Sets the coefficient of friction for this collider.|
| **Bounciness**|设置碰撞从表面反弹的程度：<br> - 值为 `0` 时：表示没有弹力;<br> - 值为 `1` 时：表示没有能量损失的完全回弹（忽略摩擦力）<br>- 值大于1时：会给 Rigidbody / Collider 增加能量，导致回弹到更高的高度。<br> Sets the degree to which collisions rebound from the surface.|

##### Friction / Bounce Combine 合并模式
Unity6新增参数，在历史版本中，理论上可以通过代码主动实现相关功能。当两个碰撞体交互时，用于定义如何合并双方的摩擦力和弹力值。<br>
可选模式包括`Average`、`Mean`、`Multiply`、`Minimum`、`Maximum`。其中，`Friction Combine`的默认模式为`mean`；`Bounce Combine`的默认模式为`Maximum`。当两个`collider`设置不同的Friction/Bounce时，按照Average、Mean、Multiply、Minimum、Maximum的优先级从高到低进行选取。<br>
These parameters are new to Unity 6. In earlier versions, equivalent behavior may be achievable through scripting. They determine how the friction and bounciness values of two colliding colliders are combined during interaction.<br>
Available modes include `Average`, `Mean`, `Multiply`, `Minimum`, and `Maximum`. The `default mode` for `Friction Combine` is `Mean`, while the `default mode` for `Bounce Combine` is `Maximum`. When two colliders are set with different Friction or Bounce combine modes, the mode with the highest priority among Average, Mean, Multiply, Minimum, and Maximum (in descending order of priority) will be used.

#### · Gizmos
所有Gizmos的绘制工作都必须放在`OnDrawGizmos`或`OnDrawGizmosSelected`。<br>
OnDrawGizmos()在每一帧都会被调用，无论该gameobject是否被选择，适合绘制需要始终显示的辅助信息；OnDrawGizmosSelected()仅当该脚本所挂载的 GameObject 在 Hierarchy 或 Scene 视图中被选中时才会被调用。<br>
相关函数可以参照手册中的内容进行学习 https://docs.unity.cn/cn/current/ScriptReference/Gizmos.html <br>
All Gizmos drawing must be placed within the `OnDrawGizmos` or `OnDrawGizmosSelected` methods.<br>
OnDrawGizmos() is called every frame, regardless of whether the GameObject is selected. It is suitable for drawing helper information that needs to be displayed at all times.<br>
OnDrawGizmosSelected() is called only when the GameObject to which the script is attached is selected in the Hierarchy or Scene view.

#### · SerializeField
强制Unity对`private`字段进行序列化。unity默认只对`public`字段进行序列化<br>
序列化系统可执行以下操作:<br>
<space>- 可序列化（可序列化类型的）公共非静态字段。<br>
<space>- 可序列化标记有 SerializeField 属性的非公共非静态字段。<br>
<space>- 不能序列化静态字段。<br>
<space>- 不能序列化属性。<br>
Forces Unity to serialize `private` fields. Unity does not serialize private fields by default; it only serializes `public` fields.

#### · inheritance
在C#中一个类只能直接继承至一个父类。
在c#中`protected virtual`和`virtual protected`等价。






