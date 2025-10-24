# Volume

任意の成分に対して事前に AnimationCurve でとりうる値を設定し、それら複数の成分をまとめて１つのコントローラで 0.0～1.0 の範囲で反映することが出来る機能を提供します。

## 手順

### コントローラの追加と設定

GameObject に対して VolumeController コンポーネントを追加します。

追加した VolumeController を判別する為に Label を設定してください。

Label を空の状態としている場合は後述される Label 選択で GameObject 名のみが表示されます。

### 成分の追加と設定

コントローラを追加したオブジェクト、またはコントローラを持つオブジェクトの子オブジェクトに対して成分コンポーネントを追加します。

現在提供している成分コンポーネントは以下になります

| コンポーネント | 成分 | 対象 |
| --- | --- | --- |
| VolumePosition | ローカル座標 | Transform.localPosition |
| VolumeRotation | ローカル回転 | Transform.localEulerAngles |
| VolumeScale | ローカル拡縮 | Transform.localScale |
| VolumeBlendShape | ブレンドシェイプ | SkinnedMeshRenderer.SetBlendShapeWeight() |

追加した成分コンポーネントでは対応する VolumeController コンポーネントを割り当てる必要があります。

Controller の項目をクリックするとドロップダウンで VolumeController の オブジェクト名と Label が列挙されるので、選択して割り当ててください。

Controller が正しく割り当たっていると Value の項目が出現し、VolumeController の Value を直接変更することが出来ます。

他の項目は各成分に対してとりうる値を AnimationCurve で設定することになります。

### 独自成分への対応

現在対応されている成分以外にも VolumeController で制御したい場合は VolumeElement を継承してコンポーネントを作成することで実現できます。

VolumeBlendShape コンポーネントを参考にしてみてください。