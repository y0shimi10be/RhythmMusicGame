# 「Will You Play the Music?」
## 概要
<img width="500" height="279" alt="README_ScreenShot_RhythmMusicGame01" src="https://github.com/user-attachments/assets/ecc56889-4dad-4ce9-944a-8e435d760dde" />
<img width="500" height="279" alt="README_ScreenShot_RhythmMusicGame04" src="https://github.com/user-attachments/assets/ef86149b-a66a-4e77-a1bd-a6270fe95ff7" />   
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame02" src="https://github.com/user-attachments/assets/62572a07-aaf7-4a83-97ae-b0d45533b798" />
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame03" src="https://github.com/user-attachments/assets/e7872e15-26ba-4f58-b1a9-ea0d9b5d3f34" />
<img width="333" height="186" alt="README_ScreenShot_RhythmMusicGame05" src="https://github.com/user-attachments/assets/a126228e-8fe5-4167-9f53-bd7e1f480923" />

手が小さい人でも遊びやすい音楽ゲームを目指して制作しました。  
  
## 制作者情報 <a id="author-info"></a>

| 項目 | 内容 |
|------|------|
| **制作者名** | 戸邉 良美 |
| **リポジトリ名** | RhythmMusicGame |
| **GitHub URL** | https://github.com/y0shimi10be/RhythmMusicGame |
| **作成日** | 2026/11/16～2026/12/06|
| **Unity バージョン** | Unity 6（URP） |

---

## 使用技術
- 言語: C#
- フレームワーク: Unity
- その他: GitHub, Figma, Adobe Photoshop, Adobe Media Encoder

## なぜ作ったのか(動機・課題意識)
年々デバイス(スマートフォン)の本体サイズが大きくなるにつれ、  
手が小さいので画面中央のノーツに手が届かなくなってしまった(本体サイズの影響でミスが増えた)。  
それを解決するためタップする箇所を画面の左右端にすることで、より多くの人が遊びやすいゲームを作ろうと考えた。
  
## 起動方法
・Unityでこのプロジェクトを開き、Assets/ScenesのTitleSceneを開いて、再生ボタンを押す。  
・次のURLから起動する https://unityroom.com/games/will_you_play_the_music
  
## 操作方法   
■ブラウザ版  
画面右の判定ラインにノーツが到達した時に、  
・通常ノーツ(金)：Spaceキーor左クリック  
・ダブルタップノーツ(透明)：Spaceキーor左クリック + Fキー  
■スマホ版  
・通常ノーツ(金)：画面右の判定ラインをタップ  
・ダブルタップノーツ(透明)：画面右の判定ラインと、画面左のボタンを同時にタップ  
  
## 工夫した点・学んだこと 
・譜面作成時、保守の属人化や外部ツールの仕様変更やリスクを避けるため、標準機能のTimeLineのみで実装した。  
・ノーツ設計時に継承を使うことで、変更に強い設計にした。  
・画像Assetに対しアンカー設定や9スライス前提の素材制作等、様々な端末でも崩れにくいレイアウトや設計、流用しやすいAssetの構成を心掛けた。  
  
## 今後の課題
・現在は「ノーツを少しずつ下へ動かす」という形式だが、  
　フレームレート（FPS）の揺れや処理落ちが積み重なると、実際の曲のタイミングとノーツの位置がズレてしまうデメリットがある。  
　なので「曲の再生時刻からノーツの位置を計算する」方式に修正予定  
・譜面データの作成時にタップのタイミングが分かりやすいエディターの作成、  
　曲データ作成時にJSONデータの読み込み/書き込みで作成出来る機能など、実務でのチームのニーズを踏まえた仕組みの実装  
・より簡潔なコード、より適切なオブジェクトへデータを持たせる等のリファクタリング  
・ハイスコア更新機能等、ユーザー体験をさらに高めるためのブラッシュアップ
  
## ライセンス  
■Unity Asset Store  
Action Soundtrack MP3　https://assetstore.unity.com/packages/audio/music/orchestral/action-soundtrack-mp3-70362  
  
■生成AI(Gemini)  
・曲選択時の音楽ジャケット画像  
・音楽アセット  
