# 「Will You Play the Music?」
## 概要
手が小さい人でも遊びやすい音楽ゲーム  
<img width="400" height="223" alt="README_ScreenShot_RhythmMusicGame01" src="https://github.com/user-attachments/assets/2f98fc53-cbe9-4fc4-b639-9e0c4570595c" />
<img width="400" height="223" alt="README_ScreenShot_RhythmMusicGame02" src="https://github.com/user-attachments/assets/d4a4438c-937e-4932-a0f2-822102581516" />
<img width="400" height="223" alt="README_ScreenShot_RhythmMusicGame03" src="https://github.com/user-attachments/assets/6ac1cd7d-ef9a-4e0d-ae5f-08a9921e5ab6" />
  

  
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
Unityでこのプロジェクトを開き、Assets/ScenesのTitleSceneを開いて、再生ボタンを押します。
  
## 操作方法   
■ブラウザ版  
画面右の判定ラインにノーツが到達した時に、  
・通常ノーツ(金)：Spaceキーor左クリック  
・ダブルタップノーツ(透明)：Spaceキーor左クリック + Fキー  
■スマホ版  
画面右の判定ラインにノーツが到達した時に、  
・通常ノーツ(金)：画面右の判定ラインをタップ  
・ダブルタップノーツ(透明)：画面右の判定ラインと、画面左のボタンを同時にタップ  
  
## 工夫した点・学んだこと 
・譜面作成時、保守の属人化や外部ツールの仕様変更・有料化リスクを避けるため、標準機能のTimeLineのみで実装した。  
・ノーツ設計時に継承を使うことで、変更に強い設計にした。  
・画像Assetに対しアンカー設定や9スライス前提の素材制作等、様々な端末でも崩れにくいレイアウトや設計、流用しやすいAssetの構成を心掛けた。  
  
## 今後の課題
・より簡潔なコード、より適切なオブジェクトへデータを持たせる等のリファクタリング  
・曲データ作成時にJSONデータの読み込みで作成出来たり、譜面データの作成時にタップのタイミングが分かりやすいエディターの作成等、実務でのチームのニーズを踏まえた仕組みの実装  
・ハイスコア更新機能等、ユーザー体験をさらに高めるためのブラッシュアップ
  
## ライセンス  
・曲選択時の音楽ジャケット画像  
・音楽アセット  
これらに生成AIを使用  
