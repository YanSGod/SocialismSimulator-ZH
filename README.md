<p align="center">
  <img src="docs/cover.png" width="100%" alt="Socialism Simulator · 社会主义模拟器 简体中文汉化补丁 · YanSGod">
</p>

<p align="center">
  <strong><a href="https://github.com/YanSGod/SocialismSimulator-ZH/releases/download/v1.1.1/SocialismSimulator-SimplifiedChinese-1.1.1-9507342.zip">下载汉化补丁 v1.1.1</a></strong>　·　<a href="https://yansgod.github.io/SocialismSimulator-ZH/#verify">校验下载包</a>　·　<a href="docs/README.md">安装与还原</a>　·　<a href="https://steamcommunity.com/app/1669360/discussions/0/519767375157963337/">Steam 讨论</a>　·　<a href="README_EN.txt">English</a>
</p>

<p align="center"><strong>Steam Windows 版 · Build 9507342</strong>　｜　需安装原版游戏　｜　中英俄共用原版四个存档槽</p>

# 社会主义模拟器（Socialism Simulator）简体中文汉化补丁

## 七万两千人，七万两千份粮食

教程里，政务簿上的粮食刚好够用。再翻几页，住房和电力却都不够。这时，国内出现了独立报刊，头一个抨击的竟是我们「最最诚实的党」！

> 对了，我说到哪儿了……这些报纸怎么办？

《Socialism Simulator》（社会主义模拟器）的这份社区汉化保留了英语和俄语，在主菜单新增了**中文**。从四个政党的开场白到最后的结局，2,551 条译文以俄文为底本，对照英文和事件脚本，既交代清楚决策的条件与代价，也尽量留住人物话里的挖苦和自嘲。

<p align="center">
  <a href="docs/parties.png"><img src="docs/parties.png" width="49%" alt="选择政党，查看各党的主张与目标"></a>
  <a href="docs/policies.png"><img src="docs/policies.png" width="49%" alt="政务簿中的内政页与中文教程"></a>
</p>

<p align="center"><sub>选择政党　／　政务簿与内政　·　点击查看游戏原图</sub></p>

**v1.1.1 排版更新**　四条路线的开场和结局按句分行，旁白在框内居中。普通对话保留左对齐，姓名与正文对齐，选项有独立的空间。建设页底部的费用、百科目录末行和决策数值也重新排过。

## 安装或升级

1. 退出游戏，下载[玩家 ZIP](https://github.com/YanSGod/SocialismSimulator-ZH/releases/tag/v1.1.1)，**完整解压**到单独的文件夹。选文件名以 `SocialismSimulator` 开头的压缩包，`Source code` 里没有补丁。
2. 运行 `SS-ZH.exe`，核对游戏目录，点 **安装或升级**。已安装 v1.0.0 或 v1.1.0，且原版备份完好时可直接升级。安装器离线运行，未签名，[源码](Installer.cs)随包提供。请保留安装器和游戏目录中的 `.bak` 备份。
3. 从 Steam 启动，在主菜单右上角选择 **中文**。变暗的是当前语言。

**主菜单还写着 1.0.0？** 那是游戏自己的版本号。更新汉化后它也不会变。请看安装器上的补丁版本，进游戏后再看右上角有没有「中文」。

**原版进度可以接着玩。** 在主菜单切换语言后，读取原来的存档就行。三种语言共用四个原版槽位，覆盖一个槽位会影响所有语言。旧版汉化 v1.0.0 的独立存档保留在原处，新版不会导入它们。

要恢复原版，请退出游戏，用同一安装器点 **还原原版**。这不会回退游戏进度。详细操作见[图文说明](docs/README.md)。

<details>
<summary>核对下载文件与测试范围</summary>

**v1.1.1** · `SocialismSimulator-SimplifiedChinese-1.1.1-9507342.zip` · 9,449,247 字节

SHA-256

```text
135d3635bd8e192763affae2891d8e165237b40bd00028fe63c3aa68a7fac079
```

在隔离副本中核对了 20 页开场、30 页结局和 46 页百科的显示，抽查了普通对话、决策和政务簿。四个存档槽经过八次跨语言读档测试，每次包含 243 组已知决策和一组未知数据。测试使用合成存档和脚本跳转，尚未逐一通关所有路线，也未验证 Steam 云存档或成就。部分共用插画中的小字和原版标志保持原样。

</details>

## 反馈与致谢

遇到错译、漏字或文字遮挡，欢迎[提交问题](https://github.com/YanSGod/SocialismSimulator-ZH/issues)或在 [Steam 主题](https://steamcommunity.com/app/1669360/discussions/0/519767375157963337/)留言。请附截图、所选政党、游戏年份和触发步骤，存档问题请注明保存与读取时的语言，剧情请标记剧透。

原作与发行 [Sempiternal Rain](https://store.steampowered.com/app/1669360/Socialism_Simulator/)　·　非官方简体中文汉化 **YanSGod**

使用 [Fusion Pixel Font](https://github.com/TakWolf/fusion-pixel-font) 与 [Noto Sans SC](https://github.com/notofonts/noto-cjk)，字体许可随包附在 `licenses`。制作工具包括 [UndertaleModTool](https://github.com/UnderminersTeam/UndertaleModTool)、Pillow 和 fontTools。翻译、界面文字和程序使用了生成式 AI（OpenAI Codex），并对照脚本和游戏画面抽查。

<sub>Unofficial Simplified Chinese translation patch for Socialism Simulator on Steam. Requires the original Windows game, build 9507342. English, Russian and Simplified Chinese share the four original save slots.</sub>
