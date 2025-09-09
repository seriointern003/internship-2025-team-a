# 初回セットアップ手順

> このリポジトリは **main 直 push 禁止**／**Pull Request（PR）必須** です。
> 大きいバイナリは **Git LFS** を使用します。

## 1. 事前準備（1 回だけ）

- Git をインストール

  - Windows: `winget install Git.Git`
  - macOS: `brew install git`
  - Ubuntu: `sudo apt-get update && sudo apt-get install -y git`

- Git LFS をインストール

  - Windows: `winget install GitHub.GitLFS`
  - macOS: `brew install git-lfs`
  - Ubuntu: `sudo apt-get install -y git-lfs`
  - その後: `git lfs install`

> GUI 派は **GitHub Desktop** でも OK（認証が簡単です）。

## 2. リポジトリを取得（認証方法はどちらか）

### A) SSH（おすすめ）

1. SSH 鍵を作成（未作成なら）
   `ssh-keygen -t ed25519 -C "あなたのメール"` → Enter 連打で OK
2. 公開鍵（`~/.ssh/id_ed25519.pub`）を GitHub → **Settings → SSH and GPG keys → New SSH key** に貼り付け
3. 接続テスト: `ssh -T git@github.com`
4. クローン:

   ```bash
   git clone git@github.com:<org>/<team-repo>.git
   cd <team-repo>
   ```

### B) GitHub Desktop / gh CLI（任意）

- GitHub Desktop で **Clone repository** → `<org>/<team-repo>` を選択
- もしくは gh:

  ```bash
  gh auth login
  gh repo clone <org>/<team-repo>
  cd <team-repo>
  ```

## 3. LFS を同期

```bash
git lfs install        # 初回だけ
git lfs pull           # LFSの実体を取得
```

## 4. 作業ブランチを切る

```bash
git switch -c feature/<作業名>
```

- ブランチ名例: `feature/login-ui`, `fix/typo-readme`

## 5. 変更 → コミット → プッシュ

```bash
# 変更する
git add .
git commit -m "feat: 〜〜を実装"   # 例: feat/fix/docs/chore など

# 初回のみ -u を付けて上流設定
git push -u origin feature/<作業名>
```

## 6. PR を作成して提出

1. GitHub 上で **New pull request**（base: `main`, compare: `feature/<作業名>`）
2. PR テンプレートに沿って記載
3. CI が通るまで修正
4. **メンターのレビュー承認後にマージ**（自分では main へ直 push できません）

## 7. 最新の main を取り込む（作業を続けるとき）

```bash
git switch main
git pull origin main

git switch feature/<作業名>
git merge main          # 競合があれば解消してコミット
# or: git rebase main   # （慣れている人向け）
```

## 8. Git LFS の注意（重要）

- でかいファイル（例: Unity の `*.asset` 等）は **自動で LFS 管理**されます（`.gitattributes` 済み）。
- 100MB を超える通常ファイルは GitHub が拒否します。LFS 未対象の大きな拡張子を追加する場合は：

  ```bash
  git lfs track "*.psd"     # 例
  git add .gitattributes
  git add <大きいファイル>
  git commit -m "chore(lfs): track psd"
  ```

- クローン直後にファイルが「数行のテキスト（LFS ポインタ）のまま」なら `git lfs pull` を実行してください。

## 9. よくあるエラーと対処

- `Permission denied (publickey)`
  → SSH 鍵が未登録 or 読み込まれていません。**2.A** の手順を再実施。
- `GH001: Large files detected` / `exceeds file size limit of 100.00 MB`
  → そのファイルを LFS 対象にしてからコミットし直す（上の「Git LFS の注意」参照）。
- `Updates were rejected because the remote contains work…`（push できない）
  → `git pull --rebase origin main` で最新を取り込み、再 push。
- **main に push できない**
  → 仕様です。**PR を作成**してください。

## 10. 開発の基本ルール（抜粋）

- 作業は必ず **feature/** ブランチで。**main 直 push 禁止**。
- PR は小さく、こまめに（レビューしやすく）。
- コミットメッセージ例：`feat: 〜`, `fix: 〜`, `docs: 〜`, `chore: 〜`。
- 質問は GitHub Issues でタイトル明確に（再現手順・ログを添付）。

---

### 置換して使う値

- `<org>`：例 `SerioInternship`
- `<team-repo>`：例 `internship-2025-team-a`
