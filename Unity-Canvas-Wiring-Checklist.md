# Unity Canvas Wiring Checklist

## 목표
OnGUI 임시 패널 대신 Canvas 기반 UI 연결.

## 1. Canvas 생성
각 씬(MainNest / BattlePrototype / OutsideAction)에 Canvas 생성.

## 2. Battle Result Canvas
Battle 씬에 아래 배치:
- Panel(root)
- Title Text
- Detail Text
- ResourceDelta Text
- NextWave Text
- Replay Button
- Go Outside Action Button
- Return Button

스크립트:
- `BattleResultCanvasPresenter`

필드 연결:
- battleManager
- sceneLoader
- root(panel)
- titleText
- detailText
- resourceDeltaText
- nextWaveText
- replayButton
- outsideActionButton
- returnButton

## 3. Ending Canvas
공통 또는 Battle/MainNest 씬에 아래 배치:
- Panel(root)
- Title Text
- Summary Text
- Stats Text
- Next Run Button
- MainNest Button

스크립트:
- `EndingCanvasPresenter`

## 4. Flow Canvas
디버그/데모 조작용 최소 패널:
- Status Text
- MainNest Button
- OutsideAction Button
- Battle Button
- Revenue Button
- RefreshBattle Button
- RunToEnd Button
- ResetRun Button

스크립트:
- `PrototypeFlowCanvasPresenter`

## 5. 권장 정리
- OnGUI 패널은 Canvas 연결 완료 후 비활성화
- 버튼 네이밍을 씬별로 통일
- Canvas는 1920x1080 기준 앵커 정리
