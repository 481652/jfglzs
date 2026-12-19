# 学生机房管理助手（jfglzs）行为分析

> 分析对象：`E:\下载\jfglzs-master`（6 个 VB.NET 反编译项目）
> 说明：源码经混淆/反编译，变量名为 `num`/`num3` 等占位符；`Internal` 目录下大量同名文件（如 `PolicyWrapper`/`ClientWrapper`、`StateStatus`/`TokenStatus`、`Attribute`/`Value`、`ContextCollection`/`MessageCollection`、`Consumer`/`Template`）多为 VB 编译器生成的 `My` 框架/窗体单例包装器，真正的业务逻辑在 `Form*.vb` 与各 `FilterStatus`/`Message`/`DatabaseWrapper` 模块中。

---

## 0. 总体定性

这是一套**机房/电子教室的"锁屏管控 + 自我保护"一体化工具**，由 6 个 VB.NET 程序组成。它本身定位于学校机房管理（jfglzs.com 官网发布的"学生机房管理助手"），但实现方式极度激进：**互相拉起、Windows 服务守护、强制关机兜底、锁屏限制鼠标（ClipCursor）、杀任务管理器与各类"破控"工具、禁 USB/CMD/注册表/防火墙、劫持浏览器快捷方式、隐藏自身文件**。

在授权机房里它是"功能"；在普通用户机器上，它表现为**典型的流氓/恶意软件特征**（无法用任务管理器结束、改不回设置、卸载需口令、被篡改会强制重启/关机、锁屏鸣叫）。

---

## 1. 整体架构与各项目角色

| 项目 | 生成 exe | 角色 | 入口 |
|---|---|---|---|
| **jfglzsn** | `jfglzsn.exe` | 主客户端 / 管控执行器（最核心，隐藏运行） | `Internal\StateStatus.vb:21` `Sub Main` → `Form1` |
| **przs** | `przs.exe` | 客户端保护程序（文件/下载/游戏/注册表策略强制 + 守护 jfglzsn） | `Internal\Attribute.vb:21` `Sub Main` → `Form1` |
| **zmserv** | `zmserv.exe` | Windows 服务，专门守护 `jfglzsn`（被结束则兜底关机） | `ProcessMonitorService.vb:131` `Main` → `ServiceBase.Run` |
| **set** | `set.exe` | 设置程序（需口令，写入全部注册表策略、部署守护、隐藏文件） | `Internal\ContextCollection.vb:21` `Sub Main` |
| **about** | `about.exe` | 用户可见主面板/控制入口（"学生机房管理助手 v12.99"） | `Internal\PolicyWrapper.vb:21` `Sub Main` |
| **uninstall** | `uninstall.exe` | 卸载清理（需口令，反向撤销 set 的一切） | `Internal\Consumer.vb:21` `Sub Main` |

### 协作 / 互相保护关系（保护环）
- **jfglzsn 拉起并守护另外两个**：`jfglzsn\Form1.vb:136` `MapState`（Timer1）检查 `zmserv` 是否在跑，不在则从 `C:\windows\jf\zmserv.dat` 复制为 `zmserv.exe`，用 `sc create zmserv binPath=... start= auto` + `net start zmserv` 安装/启动服务（`:148-149`）；不在则复制启动 `przs.exe`（`:154-159`）。
- **przs 守护 jfglzsn**：`przs\Form1.vb:65` `MoveAttribute`（Timer1）若 `jfglzsn` 被终止，就把 `jfglzsn.dat` 复制回 `jfglzsn.exe` 并重启（`:79-82`）。
- **zmserv 兜底**：`zmserv\ProcessMonitorService.vb:76` `CallClass` 每 5 秒检查——若"随机名副本"和 `jfglzsn` **同时都不存在**累计 ≥16 次（≈80 秒），调用 `ForceShutdown`（`:81`：`RtlAdjustPrivilege(19)` + `NtShutdownSystem(2)`）再 `shutdown /s /f /t 0` 强制关机。
- 结果：**单独结束 jfglzsn → przs/zmserv 立刻拉起；结束 zmserv 服务 → jfglzsn 重装并重启服务；三者全灭 → 直接关机**。普通用户几乎无法脱控。

---

## 2. jfglzsn 主程序（核心管控）

入口窗体 `Form1`（`jfglzsn\Form1.vb`）自身**完全隐藏**：`FormBorderStyle.None`、`WindowState=Minimized`、`ShowInTaskbar=False`（`:1044-1048`）。构造函数里挂了十几个 `Timer`（`:1010-1050`），统一由 `CalculateState` 初始化。

### 2.1 加载时（NewState, `:547-738`）
- 计算**随机名**：`FilterStatus.serializerStatus` = 5 位随机字母（基于 `month*day` + `Rnd`，字符为 ASCII 105+i 即 i~n 段），`m_MapperStatus="C:\Program Files (x86)\"+Mid(随机串,2,4)`（`:556-574`）。这是它自我伪装的目录名。
- 从注册表 `HKCU\Software\jfglzs` 读取配置：`zhuye`(控制服务器域名)、`dzjs`(电子教室进程路径)、`usb_jianche`、`shadu_jianche`、`cmd_jianche`、`gaowei`、`xiazai`（`:575-578`）。
- **内置巨型黑名单数组**（`:589-695`）：
  - `classStatus`(进程名)：`360safe.exe`、`HipsTray.exe`、`QQPCTray.exe`、`360taskmgr`、`iu杀毒`、`任务管理`、`虚拟桌面`、`Minesweeper/winmine/solitaire`、`wzmainnn/bandizippp/7zFMMM/360zippp`、`掌控课堂`、`夕颜若雪工具箱`、`极域`、`课堂狂欢器`、`电子教室`、`吾爱破解`、`NoTopDomain`…
  - `productStatus`(文件描述/公司名)：`Windows 命令处理程序`、`Windows Command Processor`、`Windows PowerShell`、`注册表编辑器`、`任务管理器`、`PC Hunter`、`IceSword`、`Wsyscheck`、`SnipeSword`、`Process Explorer`、`Process Hacker`、`火绒剑`、`超级进程王`、`OpenArk`、`Procmon`，以及一长串"极域杀手/再见极域/JiYu Trainer/UnMythware/学生机房Hack助手"等**破控工具名**（`:617-695`）。
- **启动即杀任务管理器**：`Process.GetProcessesByName("taskmgr")(0).Kill()`（`:696-697`）。
- 建立 **WMI 进程创建监视器**：`__InstanceCreationEvent` on `Win32_Process`，1 秒轮询（`:698-701`），回调 `CheckState`。

### 2.2 进程黑名单实时查杀（CheckState, `:294-373`）
- 新进程创建时，取其 `MainModule.FileName`、版本信息的 `ProductName+FileDescription`（`:303-307`）。
- 与 `classStatus`(进程名) / `productStatus`(描述) 比对；匹配后按等级：
  - `QueueStatus≤10`：弹出 `Form3` 提示（`ConcatState` 经 BeginInvoke）。
  - `11~16`：`processById.Kill()`（`:323`）。
  - `17~21`：若 `messageStatus<>1` 则 `Kill`+提示（`:326-329`）。
  - `>21`：`Kill` + 等待退出 + `FileSystem.Kill(fileName)` **直接删除文件**（`:330-334`）。
  - 对杀软/虚拟机类（`moduleMatched` 分支 `:338-365`）也是 Kill 并可选删文件。
- 含义：学生一开 360、火绒剑、Process Explorer、任务管理器、各类解压/虚拟机/破控工具，**直接被杀，严重违规直接删文件**。

### 2.3 电子教室（极域）守护（ResolveState, `:193-248`；InsertState, `:446-507`）
- 监视 `dzjs` 进程：未找到/`NotFound` 累计 → `ForceShutdown` + `shutdown /s /f /t 0`（`:232-234`）；被挂起 >10 次 → 锁屏 `Form2`（`:236-239`）。
- 监视极域 `TopDomain\e-Learning Class\Student` 的 `ChannelId`/`AutoLogin`（`:453-457`），篡改即提示"你修改了极域电子教室的参数！"。
- 确保 `tdfilefilter` / `tdnetfilter` 两个服务运行（`:476-496`）。

### 2.4 网络/IP 锁定（ExcludeState, `:250-292`）
- `GetWiredNetworkIP` 取真实有线 IP（排除含 "virtual" 的网卡，`:755`）。
- 拔网线 / 禁用网卡 / 修改 IP（非 `169.254.*`）→ 提示，累计>5 次 → 全屏锁屏 `Form3`（`:260-282`）。

### 2.5 USB 锁（SortState, `:176-191`）
- 检查 `SYSTEM\...\usbstor` 的 `Start`：若为 `3`(启用) 改为 `4`(禁用)，横跨 `CurrentControlSet/ControlSet001/002/003`，并锁屏提示"你修改注册表企图使用U盘！"（`:179-187`）。

### 2.6 防火墙强制关闭（InstantiateState, `:375-405`）
- 若 `EnableFirewall=1`，先提示，再用 `netsh advfirewall set allprofiles state off` 强制关防火墙并写回注册表（`:389-392`）。

### 2.7 口令与自启守护（DestroyState, `:407-444`）
- 监视 `HKCU\Software\n`（助手退出口令哈希）被改 → 强制恢复（`:410-424`）。
- 监视 `RUN` 键 `prozs` / `jfglzsn` 是否在，缺失则写回 `StartupPath\przs.exe` / `jfglzsn.exe`（`:429-440`）。

### 2.8 hosts / 路由黑名单（FindState, `:885-980`；OrderState, `:509-521`）
- 从 `http://<zhuye>/hmd_net.txt`（`zhuye` 默认由 set 写入 `www.zmyxl2008.com`）下载名单，解析"视频网站：/产品名：/IP地址："三段（`:904-918`）。
- 把 `hosts` 中未列的域名追加 `127.0.0.1 域名` 行（视频/游戏站点封锁，`:935-955`），对 IP 段执行 `route add <ip> mask 255.255.255.255 0.0.0.0`（`:966-969`）。
- 对 `route.exe` 设 IFEO `Debugger="null"` 防劫持（`:963,970`），刷新 DNS（`:975`）。
- 把 `hosts` 设为**只读+隐藏+系统**（`:973`）。

### 2.9 强制关机原语
- `ForceShutdown`（`:1002-1006`）= `RtlAdjustPrivilege(19,1,0)`(取关机特权) + `NtShutdownSystem(2)`。
- 声明但未在此片段直接调用的 `BlockInput`（`:81`）用于可能的输入封锁。

---

## 3. przs 项目（强制管控策略）

入口 `Form1`（`przs\Form1.vb`），托盘图标名为"学生机房管理助手"（`:588`）。加载 `CountAttribute`（`:413-551`）做：

### 3.1 自我改名 + 常驻
- 计算同样的随机名，**把自身 `przs.exe` 复制为 `C:\Program Files (x86)\<4字母>\<5字母>.exe`**（隐藏+系统），启动该副本后 `ProjectData.EndApp()` 退出原名（`:459-470`）——典型的**改名隐藏以逃避查杀/任务管理器**。

### 3.2 文件系统事件封锁（GetAttribute/IncludeAttribute/ViewAttribute, `:202-411`）
- 对以下目录挂 `FileSystemWatcher`：`Downloads`、桌面、文档、各盘根、及 `D/E/F:\<360安全浏览器下载>`、`ChromeCoreDownloads`、`.NET Framework` 目录（`:502-544`）。
- **Created/Changed**（`IncludeAttribute`）：新建 `exe/com/reg/bat/cmd/vbs/vbe/scr/dll/ps1/pif/msi` → 循环 `File.Delete` 并 `Kill` 对应进程（`:316-405`）。
- **Renamed**（`ViewAttribute`）：改名出 `zip/rar/7z/arj/exe/com/msi/reg/bat/cmd/vbs/vbe/scr/dll/ps1/pif` → 直接删，提示"本电脑禁止下载安装软件"（`:280-291`）。即**禁止学生下载/拷贝任何可执行与压缩包**。

### 3.3 hosts 保护（CallAttribute, `:97-131`）
- 定时检查 `hosts` 是否被删，被删则从 `hosts2` 备份恢复并提示（`:106-124`）。

### 3.4 下载/游戏注册表强制（PushAttribute, `:133-200`；DestroyAttribute, `:226-264`）
- 监测并强制写回：`Zones\3\1803=3`(禁文件下载)、`2200=1`、`NoBrowserSaveAs=1`，以及 **Chrome/Edge/Firefox** 的 `DownloadRestrictions=3`、`SaveAs=0`、`DeveloperToolsAvailability=2`（`:150-161`）。
- 一旦被改回，**直接 Kill `chrome/msedge/firefox/iexplorer/explorer`** 并重启 explorer（`:162-182`）——等于让你没法用浏览器绕过。
- 游戏禁止：强制 `Chrome\AllowDinosaurEasterEgg=0`、`Edge\AllowSurfGame=0`，Killing 浏览器（`:235-248`）。

### 3.5 守护 jfglzsn + 退出锁屏
- `MoveAttribute`（`:65-95`）：jfglzsn 挂了就重启。
- **退出密码锁屏窗体 `Form2`（`przs\Form2.vb`）**：全屏 `TopMost`、蓝底、`FormBorderStyle.None`、`WindowState=Maximized`（`:103-119`）。
  - 输入退出口令（SHA256+盐，见下），正确则 `ResetAttribute`（`:312-348`）：**Kill `jfglzsn` → 恢复 `DisableCMD=0` → `net stop zmserv` → Kill `zmserv` → `ClipCursor` 全屏 → `EndApp`**，即彻底退出需先干掉两个守护。
  - 锁屏时 `AwakeAttribute`（`:273-285`）：`ClipCursor` 把鼠标锁在 `0,0,500,100` 小区域，≥5 次触发 `Beep(2000,500)` 鸣叫。
  - "重启电脑"按钮：`shutdown /r /f /t 0`（`:358-375`）。
  - **硬编码后门式提示**：`Label2.Text = "ngfxd568bdh158" + pc_num() + "8bsdg45ybfdhg"`（`:296`），并把 `dtmm` 写入口令框文本、`czmm` 写入 `SHA256("111111")`（`:298-300`），启动 `yz.exe`（`:301`）。`pc_num()` 取计算机名末字符 ASCII（`:377-387`）。这串 `ngfxd568bdh158…8bsdg45ybfdhg` 显然是作者预留的**恢复/后门口令线索**，`111111` 是内置默认操作口令。
- **另一个锁屏 `Form4`（`przs\Form4.vb`）**：`TopMost` + `ClipCursor` 小区域 + `Beep`，`FormClosing` 默认取消（除非 `Message.tokenizer` 置真）（`:109-125`）——同样限制关闭。

---

## 4. zmserv 项目（守护服务）

`zmserv\ProcessMonitorService.vb`，Windows 服务：
- `OnStart`（`:30-61`）：同样算出随机名，建 30 秒 `Timer`（`RegisterClass`），等 `jfglzsn` 出现后切到 5 秒 `Timer`（`CallClass`）。
- `CallClass`（`:76-88`）：若随机名副本与 `jfglzsn` **都不在**，`_SetterMock++`；≥16 → `ForceShutdown`（`RtlAdjustPrivilege(19)+NtShutdownSystem(2)`，`:103-107`）+ `shutdown /s /f /t 0`。
- `OnStop`（`:91-100`）：仅停内部计时器，无自我保护逻辑（但 jfglzsn 会重装它）。
- 服务名硬编码 `Service1`（`:139`），但 set 程序注册时名为 `zmserv`，且设 `sc failure zmserv actions= reboot/60000/...`（见 §5）。

---

## 5. set 项目（设置/部署）

入口 `load.vb` 先要口令：`MessageCollection.TestContext(密码)` 与 `HKCU\Software\n` 比对（`load.vb:144-172`），口令为空则直接进 `Form1`（`:188-199`）。`Form1` 是一堆开关（`dzjs/usb_jianche/shadu_jianche/cmd_jianche/win_jian/bianhao/games_jianche/xiazai/gaowei{0,1,2}/zcb`）经 `DefineContext`（`:201-467`）落地：

- 写 `HKCU\Software\jfglzs` 各键；口令 `n = SHA256(pd_new)`（`:319`）。
- 控制 `DisableCMD/DisableRegistryTools/NoRun` 复位为 0（`:279-281`）。
- **删除并重建 `zmserv` 服务**：`sc delete zmserv` 后 `sc create zmserv binPath=… start= auto`，并 `sc failure … actions= reboot/60000/reboot/60000/reboot/60000 reset=300`（`:282,320-322`）——**服务失败即自动重启电脑**，这是核心持久化+反卸载手段。
- 操作 `usbstor Start`（3 或 4）、`RUN` 键 `prozs`/`jfglzsn`（`:301-305`）、关防火墙（`:306-308`）、`DisableLockWorkstation=1`（`:309`）、**删除 `SafeBoot\Network`**（`:311`）、`bcdedit /set {bootmgr} displaybootmenu no`（`:312`）。
- **隐藏全部自身文件**：`C:\windows\jf\` 下存 `jfglzsn.dat/przs.dat/zmserv.dat`（隐藏+系统），并把 `set.exe/uninstall.exe/about.exe/jfglzsn.exe/zmserv.exe/przs.exe` 及 `StartupPath` 目录设为隐藏+系统（`:433-452`）。
- `PushContext`（`:471-502`）：把 `zy\` 里的定制浏览器快捷方式铺到**快速启动栏、任务栏、收藏夹链接**，并设 `LinksBar Enabled=1`。
- `CreateContext`（`:506-`）：扫描桌面与公共桌面所有浏览器 exe/lnk（`360安全浏览器/Google Chrome/2345/QQ浏览器/Firefox/Edge…`），**用自带 `zy\*.exe` 覆盖**，并把原始路径写进 `HKCU\Software\360/chrome/edge/…`（`:665-745`）——即**浏览器快捷方式劫持 + 记录原路径**。
- 完成后 `Form3`（`set\Form3.vb`）提示"软件在重启电脑后自动运行"。
- `DefineContext` 还调用 `regini.exe regqx.ini`、`yl.wav→yl.reg` 等（`:284-287`），用 `regini` 收紧/恢复注册表权限。

---

## 6. about / uninstall

### about（`about\WindowsApplication1\Form1.vb`）
- 可见主窗口，标题"**学生机房管理助手v12.99**"（`:207`），菜单"系统功能(F)"：`设置`(`set.exe`)、`退出程序`、`启动小助手`、`访问官网`(→`http://www.jfglzs.com`)。
- `ComputePolicy`（`:57-69`）：若 `Software\n` 空 → 跑 `set.exe`；否则同时启动 `przs.exe`+`jfglzsn.exe`，**Kill 并重启 explorer**。
- `ManagePolicy`（`:48-54`）：`Timer1`(500ms) 检测 `jfglzsn` 是否在跑并显示状态。
- `退出程序`：若 `n` 为空跑 `set.exe`，否则弹 `Form3`（要口令退出）。是面向管理员的"总开关"面板。

### uninstall（`uninstall\WindowsApplication1\Form1.vb` + `Internal\DatabaseWrapper.vb` + `Form2.vb`）
- 加载时算随机名（`:34-56`），校验口令，调 `AssetConsumer` 后弹出 `Form2`（锁屏/口令窗）。
- **`DatabaseWrapper.AssetConsumer`（`:17-182`）是完整反向清理**：
  - Kill `jfglzsn`/`przs`(随机名)、`zmserv` 进程（`:34-39,65-66`）；
  - 删 `C:\windows\jf\` 三个 `.dat` 与目录（`:40-47`）；
  - 删 `StartupPath` 下 `jfglzsn/zmserv/przs/yl.wav/huifu.wav.exe` 并去隐藏属性（`:48-55,154-171`）；
  - 恢复 `DisableCMD/DisableRegistryTools/NoRun/DisableLockWorkstation/NoTrayContextMenu/ShowTaskViewButton` 为 0/1（`:56-58,77,121-145`）；
  - 恢复 `usbstor Start=3`、删 `RUN` 键 `prozs/jfglzsn`（含 Wow6432Node）、`bcdedit displaybootmenu yes`（`:68-72`）；
  - 删 `HKCU\Software\jfglzs` 整键、删大量 IFEO 键（`taskkill/ntsd/sethc/Magnify/route/各游戏 exe`，`:85-107`）；
  - 删 `Chrome/Edge` 策略键、恢复 Firefox/IE 下载与区域策略（`:112-134`）；
  - **`sc delete zmserv`**（`:135`）；用 `huifu.reg` 恢复注册表（`:136-142`）；恢复 hosts（从 `hosts-bak` 复制，`:117-120`）；重启 explorer（`:174-177`）。
- `Form2`（`uninstall\Form2.vb`）：口令错误显示"密码不正确"；`RegisterConsumer`（`:248-290`）口令正确才执行 `AssetConsumer`；期间同样 `ClipCursor`+`Beep` 锁屏、`FormClosing` 取消（`:306-323`），"重启电脑"按钮 `shutdown /r /f /t 0`（`:331-346`）。
- 结论：卸载**必须知道管理员口令**（SHA256 加盐，同 set），否则无法清理；清理过程也会锁屏并强制重启。

---

## 7. 关键字符串 / 注册表 / 文件 / 网络 / 口令汇总

### 注册表路径
- `HKCU\Software\jfglzs`：`zhuye, dzjs, usb_jianche, shadu_jianche, cmd_jianche, win_jian, bianhao, games_jianche, xiazai, gaowei, zcb, n, dtmm, czmm`
- `HKCU\Software\Policies\Microsoft\Windows\System`：`DisableCMD`(0/4)
- `HKCU\Software\Microsoft\Windows\CurrentVersion\Policies\System`：`DisableRegistryTools, DisableLockWorkstation`
- `HKCU\...\Policies\Explorer`：`NoRun, NoFolderOptions, NoTrayContextMenu`
- `HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Run`(含 Wow6432Node)：`prozs, jfglzsn`
- `HKLM\SYSTEM\CurrentControlSet\Services\usbstor`(+ControlSet001/2/3)：`Start`(3/4)
- `HKLM\SYSTEM\...\FirewallPolicy\StandardProfile|PublicProfile`：`EnableFirewall`
- `HKLM\SOFTWARE\Policies\Google\Chrome` & `\Microsoft\Edge`：`DownloadRestrictions=3, SaveAs=0, DeveloperToolsAvailability=2, AllowDinosaurEasterEgg/AllowSurfGame`
- `HKLM\SOFTWARE\Policies\Mozilla\Firefox`：`DisableDownloads=1, BlockAboutDownloads=1, DeveloperToolsAvailability=2`
- `HKCU\SOFTWARE\...\Internet Settings\Zones\3`：`1803, 2200`；`...\Internet Explorer\Restrictions`：`NoBrowserSaveAs`
- `HKLM\SOFTWARE\Microsoft\Windows NT\CurrentVersion\Image File Execution Options\route.exe`：`Debugger="null"`；以及被删除的游戏/工具 IFEO 键
- `HKLM\SYSTEM\ControlSet\Control\SafeBoot\Network`（被删）、`bcdedit {bootmgr} displaybootmenu`
- `HKLM\SYSTEM\CurrentControlSet\Services\Tcpip6\Parameters`：`DisabledComponents`
- `HKLM\SOFTWARE\Microsoft\WindowsStore`：`RemoveWindowsStore`
- `HKCU\Software\360|chrome|edge|2345|firefox|…`：记录被劫持前的原浏览器路径

### 文件 / 资源
- `C:\windows\jf\`（备份 `.dat`）、`C:\Windows\System32\drivers\etc\hosts`(+hosts-bak、hosts2)
- `C:\Program Files (x86)\<4字母>\<5字母>.exe`（przs 伪装副本）
- `StartupPath` 下：`jfglzsn.exe, przs.exe, zmserv.exe, set.exe, uninstall.exe, about.exe, yz.exe, 更新器.exe, yl.wav, huifu.wav, hmd_local.txt, regini.exe, regqx.ini, regqxoff.ini, SpecialSet.exe, zy\(浏览器包)`

### 网络
- 下载 `http://<zhuye>/hmd_net.txt`（默认 `www.zmyxl2008.com`）；`WebClient.DownloadFile` 到 `c:\1.txt`（jfglzsn `:897-898`）
- `Ping 223.5.5.5` 测网（jfglzsn `:893`）
- `route add <ip> mask 255.255.255.255 0.0.0.0` 黑名单 IP 黑洞
- 访问 `http://www.jfglzs.com`、`/c1.html`、`/software/bangzhu.htm`、`/c16.html`（about/set）

### 硬编码口令 / 哈希
- 口令哈希盐：`"bfdshgs"`（所有 `FilterStatus.DeleteState`/`Message.CloneAttribute`/`MessageCollection.TestContext`/`DatabaseWrapper.FlushConsumer` 均 `SHA256(pw+"bfdshgs")`）。
- 退出/操作口令存于 `HKCU\Software\n`（哈希值）。
- 内置默认操作口令线索：`ngfxd568bdh158` + 计算机名末字符 ASCII + `8bsdg45ybfdhg`（przs `Form2.vb:296`）；`czmm = SHA256("111111")`（przs `Form2.vb:299`）→ **`111111` 是预留默认口令**。
- set 程序拒绝 `123456` 这类弱口令（set `Form1.vb:177` 附近）。

---

## 8. 可疑 / 恶意特征清单

1. **反卸载的自我防护环**：jfglzsn ↔ przs ↔ zmserv（Windows 服务，失败自动重启机器）互相拉起；全灭则**强制关机**（`zmserv\ProcessMonitorService.vb:81-83`、jfglzsn `:234, :1002`）。
2. **锁屏勒索式 UX**：违规或退出口令窗用 `ClipCursor` 把鼠标锁在小矩形、全屏 `TopMost`、`Beep(2000,500)` 鸣叫（`przs\Form2.vb:273-285`、`Form4.vb`、`jfglzsn\Form2/Form4.vb`、`uninstall\Form2.vb:306-318`）。
3. **杀任务管理器与反分析工具**：启动即 `taskmgr.Kill()`（jfglzsn `:696`）；WMI 实时监控并 Kill/删 `Process Explorer/PC Hunter/IceSword/火绒剑/Process Hacker/360` 等（`:294-373`、`productStatus` 列表）。
4. **系统功能阉割**：`DisableCMD=4`、禁注册表编辑器、禁"运行"、禁文件夹选项、禁安全模式带网络、关防火墙、禁 USB、禁下载/保存/开发者工具（多浏览器组策略）。
5. **持久化**：`RUN` 自启 + `zmserv` 服务 `start=auto` + `failure=reboot` + 文件隐藏为系统属性 + 改名到 `Program Files (x86)` 随机目录。
6. **防篡改（反调试式自愈）**：注册表口令、下载策略、游戏策略、hosts 被改立即恢复并弹警告，多次违规触发重启/锁屏/关机。
7. **浏览器劫持**：用自带 `zy\` 浏览器覆盖桌面/公共桌面快捷方式，并记录原路径（set `Form1.vb` `PushContext`/`CreateContext`）。
8. **后门/恢复线索**：作者预留 `ngfxd568bdh158…+8bsdg45ybfdhg` 与默认 `111111` 口令（przs `Form2.vb:296-300`）。
9. **隐身**：主窗体无边框、最小化、不在任务栏；exe 与备份目录均设 `Hidden+System`。

---

## 一句话总结

**jfglzs 是一套"以守护服务+互相拉起+锁屏/强制关机"为手段的机房管控软件**：`set` 部署策略并把自己伪装隐藏、装成开机自启的 `zmserv` 服务；`jfglzsn` 实时杀进程/锁网络/禁 USB/禁防火墙/封锁下载；`przs` 守护前者并强制文件与浏览器下载策略；`about` 是管理面板；`uninstall` 需口令才能反向清理。其行为在受管机房属"功能"，但在未取得用户同意的普通机器上具备明显的流氓/恶意软件特征（难以终止、强制重启关机、锁屏鸣叫、反卸载、系统功能封锁）。

> 所有引用均来自 `E:\下载\jfglzs-master` 下对应 `.vb` 文件，行号已标注；其余 `Internal` 同名文件多为 VB 自动生成的 `My` 框架包装器，非业务逻辑。
