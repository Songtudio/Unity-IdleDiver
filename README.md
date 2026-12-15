# 🤿 IdleDiver

<img width="288" height="515" alt="스크린샷 2026-12-15 오후 3 59 03" src="https://github.com/user-attachments/assets/9d72cef0-8ff1-41b2-a3f1-c3897b0edc3a" />
<img width="289" height="511" alt="스크린샷 2026-12-15 오후 3 58 54" src="https://github.com/user-attachments/assets/7272fb9e-d33c-4bd7-a732-7f5200220c7e" />

Unity로 제작한 세로형 2D 수중 탐험 방치형 게임. 물고기를 자동으로 포획해 재화를 모으고, 장비 강화와 새 무기 획득을 통해 다음 스테이지 공략.

5개 스테이지, 물고기 3종, 무기 4종, 영구 강화 6종.

<br/>

## 🎮 플레이 흐름

1. 기본 무기인 작살로 물고기를 포획해 코인(Coin) 획득.
2. 코인으로 장비를 강화하거나 무작위로 제시되는 미보유 무기 후보 최대 2종 중 하나 선택. 획득 순서에 따라 무기 공격력과 강화 비용 변동.
3. 스테이지 내 물고기를 모두 포획하면 다음 스테이지로 이동. 산소가 부족하면 산소통에서 자동 보충 후 사냥 재개.
4. 3스테이지 클리어 후 환생 가능. 더 높은 스테이지를 클리어할수록 더 많은 진주(Pearl) 획득. 환생 시 코인, 무기 획득 및 강화 상태, 스테이지 진행도 초기화. 진주와 영구 강화 유지.

| 무기 | 공격 방식 |
| --- | --- |
| Harpoon | 대상을 향해 직선으로 작살 발사 |
| Fishing Net | 대상 위치를 중심으로 범위 피해 |
| Electric Shocker | 잠수부 주변 물고기에게 피해 및 기절 효과 |
| Vortex Cannon | 범위 내 물고기를 끌어당기며 지속 피해 |

<br/>

## 🧭 게임 설계

- **자동 사냥과 산소**\
  물고기 분포에 따라 이동 경로와 공격 범위 변화. 산소 자동 보충, 코인 강화로 산소 소모량 감소, 영구 강화로 최대 산소량 증가.
- **두 가지 성장 방식**\
  일반 무기 강화로 공격력 증가. 진주를 사용한 영구 강화로 이동 속도, 최대 산소량, 무기별 사거리, 범위, 쿨타임 개선 및 작살 관통 추가.
- **플레이 피드백**\
  무기별 쿨타임, 피격 및 코인 획득 이펙트, 작살 반동과 장전 상태 표시. 게임 시작 또는 마지막 입력 후 2분간 햅틱 활성화. 설정에서 햅틱 비활성화 가능.
- **조작과 진행 편의**\
  강화 버튼을 길게 눌러 연속 강화. 진행도 로컬 자동 저장 및 모바일 Safe Area 대응.

<br/>

## 🛠️ 기술 설계

| 영역 | 구현 |
| --- | --- |
| 자동 플레이 | `PlayerFSM`에서 대상과의 거리, 생존 여부, 남은 산소량에 따라 `Move`, `Attack`, `Breathe` 상태 전환 |
| 밸런스 데이터 | 무기와 물고기 스탯, 스테이지 구성, 무기 획득 순서별 비용, 환생 보상을 ScriptableObject로 관리 |
| 리소스 및 비동기 | 물고기, 투사체, 공격 이펙트 풀링. Addressables 핸들 해제 시점 관리. UniTask 및 `CancellationToken`으로 수명이 끝난 작업 취소 |
| 공통 모듈 | Unity Package Manager로 팝업, 풀링과 스프라이트 캐시, 공통 유틸리티, 햅틱 모듈 로드. DOTween으로 UI 및 전투 연출 |
| 검증 | Unity Test Framework의 Edit Mode로 저장, 복원, 성장 규칙 검증. Play Mode로 맵 로딩 및 취소, 전투, 씬 전환 검증 |

<br/>

## ▶️ 프로젝트 실행

1. Unity Hub에서 **Unity 6000.3.15f1**로 `IdleDiver/` 폴더 열기. 최초 실행 시 Git 설치 및 인터넷 연결 필요.
2. 패키지 임포트 후 `Assets/Scenes/Splash.unity`를 열고 Play. 초기화 완료 후 `Main` 씬으로 자동 전환.
3. **Window → General → Test Runner**에서 Edit Mode 및 Play Mode 테스트 실행.

<br/>

## 📁 프로젝트 구조

```text
IdleDiver/
├─ Assets/
│  ├─ AddressableAssetsData/    Addressables 설정과 에셋 그룹
│  ├─ Prefab/                  씬 오브젝트, 팝업, 풀링용 프리팹
│  ├─ Scenes/                  Splash, Main
│  ├─ Scriptable Objects/      스테이지, 무기, 물고기, 해금 및 환생 데이터
│  ├─ Scripts/
│  │  ├─ GameManager.cs        초기화, 스테이지 전환, 환생 처리
│  │  ├─ SaveManager.cs        로컬 저장과 복원
│  │  ├─ Player/               자동 플레이 상태와 장비
│  │  ├─ Fish/, Map/, Weapon/  물고기, 스테이지, 무기별 전투
│  │  ├─ Popup/, Rebirth/, UI/ 팝업, 영구 강화, HUD
│  │  └─ Tests/                Edit Mode 및 Play Mode 테스트
│  └─ Texture/                 배경, 캐릭터, 무기, 이펙트, UI 스프라이트
├─ Packages/                  Unity 패키지 설정
└─ ProjectSettings/           Unity 버전 및 프로젝트 설정
```
