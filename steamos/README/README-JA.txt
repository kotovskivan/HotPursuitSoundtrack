HOT PURSUIT SOUNDTRACK  v1.0 — STEAM DECK / STEAMOS
Need for Speed Hot Pursuit（2010）と Hot Pursuit Remastered に自分の曲を。
ファンが作った無料ツール：Kitivski + Claude。Electronic Arts、Criterion Games、Stellar Entertainment とは関係ありません。
サイト：https://kotovskivan.github.io/HotPursuitSoundtrack/
ほかの言語 — このフォルダーのほかのファイル（翻訳は AI によるもの）。

必要なもの
  - Steam Deck（SteamOS）、デスクトップモード。
  - Steam の Need for Speed Hot Pursuit Remastered と / または Hot Pursuit（2010）。
  - ブラウザー：Firefox または Chrome（Discover から）。
  ほかには何もいりません：MOD マネージャーも、Steam の起動オプションも不要です。

使い方
  1. zip を丸ごと（右クリック → Extract）デスクトップか Downloads に展開します。
  2. 「First Launch」をダブルクリック。実行するか聞かれたら — はい。
     SteamOS では「Hot Pursuit Soundtrack.exe」はダブルクリックで開きません — 正常です。
  3. 言語 → 起動。初回の起動は 1 分ほどかかり、そのあとウィンドウが開きます。
     次回から：アプリケーションメニュー → ゲーム → Hot Pursuit Soundtrack（またはこのフォルダーの「Launch」）。
  4. プログラムがゲームを自動で見つけます（まず Remastered。2010 は「ゲームとプロファイル」→ ゲーム）。
  5. 曲を追加し、再生場所にチェック → ゲームを閉じる →「ゲームにインストール」。
     プログラムは曲をゲームのフォルダーに直接書き込み、元のファイルのコピーを保存します（data/backup）。
  6. ゲームモード → いつもどおりゲームを起動します。

オフライン
  オンライン（他のプレイヤーとのレース）は自己責任で：念のため、先に「オリジナルに戻す」を押してください。

元に戻す / 削除
  「オリジナルに戻す」でゲーム本来の音楽に戻ります。Steam → ゲーム → プロパティ → インストール済みファイル →
  「ゲームファイルの整合性を確認」でも同じです。
  削除：それぞれのゲームで「オリジナルに戻す」、それからこのフォルダーを削除。
  + アプリケーションメニューの項目：~/.local/share/applications/hot-pursuit-soundtrack.desktop
  + ブラウザーウィンドウのプロファイル（Discover の Firefox）：~/.var/app/org.mozilla.firefox/data/hot-pursuit-soundtrack-window — Chrome の場合：~/.var/app/com.google.Chrome/data/hot-pursuit-soundtrack-window

うまくいかないとき
  - 「ゲームを閉じて、もう一度お試しください」— ゲームが起動中です。閉じてもう一度「ゲームにインストール」。
  - ログ：data/log.txt と data/steamos-start.log。
  - 最初からやり直す：「オリジナルに戻す」、プログラムを閉じて「data」フォルダーを削除（Music の曲は残ります）。
  - バグを報告：https://forms.gle/StNa4GFZRHckFVpi8（何をしたか + ログの最後）。

---------------------------------------------------------------------
Need for Speed と Hot Pursuit は Electronic Arts Inc. の商標です。
Electronic Arts、Criterion Games、Stellar Entertainment が作成・承認・サポートしたものではありません。
ソースコード：「source」フォルダー（GPL v3）。クレジットとライセンス：THIRD-PARTY.txt。
