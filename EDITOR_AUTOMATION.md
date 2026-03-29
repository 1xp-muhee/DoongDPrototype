# DoongD Editor Automation

추가된 Unity Editor 자동화 메뉴:

## Sample Data
- `DoongD/Generate/Sample Data Assets`
  - EnemyData / WaveData / PrototypeWaveCatalog 자동 생성
  - Raiders / Militia / Investigators / Refugees 샘플 포함

## UI Canvas
- `DoongD/Generate/Battle UI Canvas`
  - Battle 결과 Canvas 골격 생성
- `DoongD/Generate/Ending UI Canvas`
  - Ending Canvas 골격 생성
- `DoongD/Generate/Flow UI Canvas`
  - 데모 진행용 Flow Canvas 생성
- `DoongD/Generate/MainNest UI Canvas`
  - MainNest 상태/이동 UI 생성
- `DoongD/Generate/OutsideAction UI Canvas`
  - OutsideAction 액션/이동 UI 생성

## Scene Binding
- `DoongD/Generate/Auto Bind Battle Scene`
  - BattleManager / PrototypeSceneLoader / PrototypeWaveBinder 자동 연결 시도

## Build
- `DoongD/Build/Build Prototype Demo`
  - Build Settings의 활성 씬 기준 Windows 빌드 시도

## 권장 실행 순서
1. Unity에서 씬 열기
2. `DoongD/Generate/Sample Data Assets`
3. Battle 씬에서 `Battle UI Canvas`, `Ending UI Canvas`, `Flow UI Canvas`
4. MainNest 씬에서 `MainNest UI Canvas`
5. OutsideAction 씬에서 `OutsideAction UI Canvas`
6. Battle 씬에서 `Auto Bind Battle Scene`
7. Build Settings 확인 후 `Build Prototype Demo`

## 한계
- 텍스트 폰트/배치/디자인은 기본값 위주
- 실제 씬 이름/오브젝트 구조가 다르면 수동 확인 필요
- 빌드는 Build Settings와 플랫폼 모듈 설치 상태에 영향받음
