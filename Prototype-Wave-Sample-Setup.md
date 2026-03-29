# Prototype Wave Sample Setup

Unity 에디터에서 최소 샘플 데이터 세팅 순서:

## 1. EnemyData 샘플 6종
- Raiders_Grunt
- Raiders_Slinger
- Militia_Shield
- Militia_Bow
- Investigators_Hunter
- Investigators_Exorcist

권장 수치 예시:
- Raiders_Grunt: HP 12 / ATK 4 / DEF 1 / SPD 3
- Raiders_Slinger: HP 8 / ATK 5 / DEF 0 / SPD 5
- Militia_Shield: HP 16 / ATK 3 / DEF 3 / SPD 2
- Militia_Bow: HP 9 / ATK 5 / DEF 1 / SPD 4
- Investigators_Hunter: HP 11 / ATK 6 / DEF 1 / SPD 4
- Investigators_Exorcist: HP 10 / ATK 4 / DEF 2 / SPD 3

## 2. WaveData 샘플 6종
- Raider_W1_Scout
- Raider_W2_Rush
- Militia_W1_Patrol
- Militia_W2_ShieldLine
- Investigator_W1_Search
- Investigator_W2_Purge

권장 구성:
- Raider_W1_Scout: Raiders / Wave 1 / Threat 10 / Reward 10 / Penalty 4
- Raider_W2_Rush: Raiders / Wave 2 / Threat 15 / Reward 12 / Penalty 5
- Militia_W1_Patrol: Militia / Wave 1 / Threat 15 / Reward 12 / Penalty 5
- Militia_W2_ShieldLine: Militia / Wave 2 / Threat 20 / Reward 14 / Penalty 6
- Investigator_W1_Search: Investigators / Wave 1 / Threat 20 / Reward 14 / Penalty 6
- Investigator_W2_Purge: Investigators / Wave 2 / Threat 25 / Reward 16 / Penalty 7

## 3. PrototypeWaveCatalog 생성
- raiderWaves: Raider_W1_Scout, Raider_W2_Rush
- militiaWaves: Militia_W1_Patrol, Militia_W2_ShieldLine
- investigatorWaves: Investigator_W1_Search, Investigator_W2_Purge

## 4. Battle Scene 연결
- BattleManager 오브젝트에 `PrototypeWaveBinder` 추가
- waveCatalog 연결
- battleManager 연결
- bindOnStart 체크

## 5. 확인 포인트
- OutsideAction으로 fear를 높이면 faction이 Raiders -> Militia -> Investigators 순으로 바뀌는지
- Battle 진입 시 선택 웨이브가 faction에 맞게 바뀌는지
- 결과 패널에 wave label / 자원 변화량이 표시되는지
