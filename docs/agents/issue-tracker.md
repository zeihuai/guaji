# Issue tracker：本地 Markdown

本项目的 issue 和 PRD 使用 markdown 文件记录，统一放在 `.scratch/` 目录下。

## 约定

- 一个功能一个目录：`.scratch/<feature-slug>/`
- PRD 文件：`.scratch/<feature-slug>/PRD.md`
- 实现 issue 文件：`.scratch/<feature-slug>/issues/<NN>-<slug>.md`，编号从 `01` 开始
- triage 状态记录在 issue 文件顶部附近的 `Status:` 行中，状态词见 `triage-labels.md`
- 评论和沟通记录追加在文件底部的 `## Comments` 标题下

## 当技能要求“发布到 issue tracker”时

在 `.scratch/<feature-slug>/` 下创建新的 markdown 文件；如果目录不存在，先创建目录。

## 当技能要求“读取相关 ticket”时

读取用户给出的本地 markdown 路径。通常用户会直接提供路径或 issue 编号。

## 语言约定

本项目的 markdown 记录优先使用中文。
