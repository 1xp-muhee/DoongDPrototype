# Prototype Playtest Checklist v2

## 1. 기본 루프
- MainNest에서 방/유닛 추가 가능
- OutsideAction에서 fear/gold 변화 확인
- Battle 진입 시 faction 맞는 wave 선택 확인
- Battle 종료 후 결과 패널 확인
- Ending 조건 도달 시 엔딩 패널 확인

## 2. 웨이브/이벤트
- Raiders / Militia / Investigators 각각 최소 1회 진입 확인
- eventType / eventDescription 표시 확인
- bonusEnemyAttack / bonusEnemyDefense 반영 확인

## 3. 클래스/방 효과
- Support heal 동작 확인
- Controller control 동작 확인
- Tanker 생존력 차이 확인
- Forge/Kitchen/GuardPost/TrapHall 효과 확인

## 4. UX
- Replay Current Battle 동작 확인
- Go Outside Action / Return to MainNest 버튼 확인
- Canvas 연결 후 OnGUI 제거 가능 여부 확인

## 5. 버그 체크
- RefreshBattleSetup 반복 호출 시 값 중복 누적 없는지
- fear 상승 후 wave binder 재바인딩 정상 동작 확인
- StartNextRun 후 상태 초기화 확인
