HOT PURSUIT SOUNDTRACK  v1.0
在 Need for Speed Hot Pursuit（2010）和 Hot Pursuit Remastered 中放入你自己的歌曲 —— 一个程序支持两款游戏。
由粉丝制作的免费工具：Kitivski + Claude。与 Electronic Arts、Criterion Games 或 Stellar Entertainment 无关。
网站：https://kotovskivan.github.io/HotPursuitSoundtrack/
翻译由 AI（Claude）完成。

=====================================================================
功能
  - 开启或关闭游戏曲目：27 首比赛曲目和 6 首追逐曲目。
  - 把你自己的歌曲（mp3、flac、wav、ogg、m4a）作为新曲目加入。游戏里的曲目提示
    会显示你的歌名和歌手。
  - 五个位置，每个都有自己的歌曲：比赛（含对决和在线）、计时赛、Rapid Response、
    自由驾驶、追逐（Hot Pursuit 和 Interceptor 赛事以及追逐）。
  - “追逐：平滑渐入” —— 在追逐中，歌曲在 0–10 秒内从静音渐渐响起，
    而不是一下子以最大音量冲出来。
  - 来自 YouTube / YT Music 的歌曲：一首歌、播放列表或专辑的链接。
    如果是音乐视频，程序会从 YT Music 取同一首歌 —— 不带视频里的开场和小剧情。
  - Spotify 和 Deezer：一首歌、专辑或播放列表的链接（Spotify 每个链接最多 100 首；更大的播放列表 ——
    用 exportify.app 导出的 .csv 文件）。那里只提供列表，歌曲本身从 YT Music 下载。
  - 每首歌的音量：0–300 %，“自动”和过载保护。
  - 搜索、筛选、“选择”多首歌曲 → “对选中项操作”：在哪里播放、全部开启 / 关闭、音量、删除。
  - 配置：不同的曲目组合，一键切换。
  - 2010 和 Remastered：在“游戏与配置”中切换。每款游戏都保留自己的一份原始文件副本。
  - 窗口支持 14 种语言，外观像游戏菜单。动画可以关闭（⚙ 设置）。
  - Steam Deck / SteamOS：单独的 zip —— HotPursuitSoundtrack-1.0-SteamOS.zip（里面有自己的 README）。

需要
  - Windows 10 或 11（系统自带 Microsoft Edge，窗口使用它）。
  - Need for Speed Hot Pursuit Remastered（Steam 或 EA app）和 / 或 Need for Speed Hot Pursuit 2010（Steam）。
  - 不需要别的：不需要 Frosty、模组管理器、Python 或 .NET。

使用方法
  1. 把整个 zip 解压到普通文件夹（桌面、文档、D:\Mods…），
     不要解压到 Program Files。
  2. 运行“Hot Pursuit Soundtrack.exe”。
  3. 选择语言，同意条款。程序会自己找到游戏
     （先找 Remastered）。不对的话 ——“游戏与配置” → 游戏：2010 / Remastered，
     或 ⚙ 设置（底部）→ 游戏文件夹。
  4. + 添加歌曲 → 选择文件 → 勾选在哪里播放 → 保存。
     或者 ▶ 从 YT Music 导入 / ♫ 从 Spotify 导入 / ♫ 从 Deezer 导入 → 粘贴链接。
     所有歌曲都在程序旁边的“Music”文件夹里，每首歌一个编号文件夹：
     Music\1\、Music\2\…… 就是窗口中的顺序。“+ 添加歌曲”会自动创建下一个文件夹。
     手动：新建一个编号文件夹，放入歌曲文件 + 一张图片（jpg、png）作为封面。
     删除文件夹，歌曲就会从程序中消失。
     封面只用于程序窗口 —— 游戏里没有曲目封面。
  5. 每个位置至少要有一首歌（游戏在那里必须有东西可播）。
  6. 关闭游戏，然后点“安装到游戏”。程序会把歌曲直接写入游戏文件夹；
     第一次会保存一份原始文件副本（data\backup 文件夹）。
  7. 启动游戏。比赛中播放你的歌，曲目提示显示它们的名字。
  每次修改后（勾选、歌曲、换配置）—— 再点一次“安装到游戏”。
  2010 和 Remastered 分别安装：切换游戏后再点一次“安装到游戏”。

恢复原版
  “恢复原版”会从 data\backup 把游戏自己的音乐文件逐字节放回去。
  Steam 的“验证游戏文件完整性”也会恢复原版文件（你的歌会从游戏中消失 ——
  再点“安装到游戏”）。游戏更新后，程序会发现并把新文件当作原版。

离线
  程序会修改游戏的音乐文件。在线（与其他玩家比赛、Autolog）—— 风险自负：
  为了保险，在线游玩前请点“恢复原版”。

游戏在 PROGRAM FILES 中（EA app）
  如果游戏在 Program Files 里，Windows 不允许程序写入 —— 窗口会提示
  “无法访问游戏文件夹”。关闭程序，并以管理员身份运行
  （右键点击 exe → “以管理员身份运行”）。

“Windows 已保护你的电脑” / “未知发布者”
  本程序没有使用付费证书签名，所以 Windows SmartScreen 会发出警告。
  点击“更多信息”→“仍要运行”。源代码在“source”文件夹里。

文件夹里有什么
  Hot Pursuit Soundtrack.exe   程序
  app\web                      窗口（页面、14 种语言的文本）
  app\encoder                  来自 Frosty Editor 的 Sound Editor 插件的 EA 音频编码器 —— 把歌曲转成游戏的格式
  app\yt-dlp.exe               从 YouTube / YT Music 下载歌曲（Unlicense）
  source\                      本程序的源代码（GPL v3）
  README\                      本说明的其他语言版本
  data\                        首次启动时创建：你的设置、游戏原始文件的副本、游戏格式的歌曲、日志
  Music\                       你的歌曲，每首一个编号文件夹：歌曲文件、封面、song.json（歌手、歌名）
  THIRD-PARTY.txt              使用了什么、作者、许可证、链接
  压缩包中不含任何游戏或 EA 的文件。

如果出了问题
  - 日志是 data\log.txt（“游戏与配置”中的“日志”）。
  - “请关闭游戏后重试” —— 游戏正在运行，占用着自己的文件。
  - 音乐没变 —— 安装时游戏关了吗？选的是正确的游戏吗（2010 / Remastered）？
  - 从头开始：“恢复原版”，关闭程序并删除“data”文件夹（Music 里的歌会保留）。
  - “报告 Bug”（窗口底部）—— 描述你做了什么，并粘贴日志末尾。

删除
  在每款游戏（2010 和 Remastered）里点“恢复原版”，然后删除这个文件夹。
  已经删了文件夹？Steam 的“验证游戏文件完整性”会恢复原版音乐。

---------------------------------------------------------------------
Need for Speed 和 Hot Pursuit 是 Electronic Arts Inc. 的商标。
本工具并非由 Electronic Arts、Criterion Games 或 Stellar Entertainment 制作、认可或支持。
制作名单与许可证：THIRD-PARTY.txt 以及 ⚙ 设置中的“制作名单”。
