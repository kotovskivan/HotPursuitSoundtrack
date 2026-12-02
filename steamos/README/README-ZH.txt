HOT PURSUIT SOUNDTRACK  v1.0 — STEAM DECK / STEAMOS
在 Need for Speed Hot Pursuit（2010）和 Hot Pursuit Remastered 中放入你自己的歌曲。
由粉丝制作的免费工具：Kitivski + Claude。与 Electronic Arts、Criterion Games 或 Stellar Entertainment 无关。
网站：https://kotovskivan.github.io/HotPursuitSoundtrack/
其他语言 —— 本文件夹里的其他文件（翻译由 AI 完成）。

需要
  - Steam Deck（SteamOS），桌面模式。
  - Steam 中的 Need for Speed Hot Pursuit Remastered 和 / 或 Hot Pursuit（2010）。
  - 浏览器：Firefox 或 Chrome（从 Discover 安装）。
  不需要别的：不需要模组管理器，也不需要 Steam 启动选项。

使用方法
  1. 把整个 zip 解压（右键 → Extract）到桌面或 Downloads。
  2. 双击“First Launch”。如果系统询问是否运行 —— 选是。
     在 SteamOS 上双击“Hot Pursuit Soundtrack.exe”打不开 —— 这是正常的。
  3. 语言 → 启动。首次启动最多一分钟，然后窗口会打开。
     以后：应用程序菜单 → 游戏 → Hot Pursuit Soundtrack（或本文件夹中的“Launch”）。
  4. 程序会自己找到游戏（先找 Remastered；2010 ——“游戏与配置” → 游戏）。
  5. 添加歌曲，勾选在哪里播放 → 关闭游戏 →“安装到游戏”。
     程序把歌曲直接写入游戏文件夹，并保存原版副本（data/backup）。
  6. 游戏模式 → 像平常一样启动游戏。

离线
  在线（与其他玩家比赛）—— 风险自负：为了保险，先点“恢复原版”。

恢复 / 删除
  “恢复原版”会恢复游戏原来的音乐。Steam → 游戏 → 属性 → 已安装文件 →
  “验证游戏文件的完整性”效果相同。
  删除：在每款游戏中点“恢复原版”，然后删除这个文件夹。
  + 应用程序菜单项：~/.local/share/applications/hot-pursuit-soundtrack.desktop
  + 浏览器窗口配置文件（Discover 的 Firefox）：~/.var/app/org.mozilla.firefox/data/hot-pursuit-soundtrack-window —— Chrome：~/.var/app/com.google.Chrome/data/hot-pursuit-soundtrack-window

如果出了问题
  - “请关闭游戏后重试” —— 游戏正在运行；关闭它，再点一次“安装到游戏”。
  - 日志：data/log.txt 和 data/steamos-start.log。
  - 从头开始：“恢复原版”，关闭程序并删除“data”文件夹（Music 里的歌会保留）。
  - 报告 Bug：https://forms.gle/StNa4GFZRHckFVpi8（你做了什么 + 日志末尾）。

---------------------------------------------------------------------
Need for Speed 和 Hot Pursuit 是 Electronic Arts Inc. 的商标。
并非由 Electronic Arts、Criterion Games 或 Stellar Entertainment 制作、认可或支持。
源代码：“source”文件夹（GPL v3）。制作名单与许可证：THIRD-PARTY.txt。
