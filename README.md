# IdleDiver

<img width="288" height="515" alt="스크린샷 2026-12-15 오후 3 59 03" src="https://github.com/user-attachments/assets/9d72cef0-8ff1-41b2-a3f1-c3897b0edc3a" />
<img width="289" height="511" alt="스크린샷 2026-12-15 오후 3 58 54" src="https://github.com/user-attachments/assets/7272fb9e-d33c-4bd7-a732-7f5200220c7e" />



**IdleDiver**는 Unity로 만든 세로형 2D 수중 탐험 방치형 게임이에요. 잠수부가 움직이는 물고기를 추적해 자동으로 포획하고, 플레이어는 획득한 재화로 장비를 강화하거나 새 무기를 선택해 다음 스테이지를 공략해요. 5개 스테이지, 물고기 3종, 무기 4종, 영구 강화 6종을 구현했어요.

## 플레이 흐름

1. 기본 무기인 작살로 물고기를 포획해 코인(Coin)을 모아요.
2. 코인으로 보유 장비를 강화하거나, 미보유 무기 중 무작위로 제시되는 최대 두 후보에서 새 무기를 골라요. 무기 획득 순서에 따라 공격력과 강화 비용이 달라져요.
3. 스테이지의 물고기를 모두 포획하면 다음 스테이지로 이동해요. 잠수부는 산소가 부족해지면 산소통을 찾아 보충한 뒤 사냥을 재개해요.
4. 3스테이지를 클리어하면 환생할 수 있어요. 더 높은 스테이지를 클리어할수록 보상으로 받는 진주(Pearl)가 늘어나요. 환생하면 코인, 무기 획득·강화 상태, 스테이지 진행도가 초기화되고, 진주와 영구 강화는 이어져요.

| 무기 | 공격 방식 |
| --- | --- |
| Harpoon | 대상을 향해 직선으로 작살을 발사해요. |
| Fishing Net | 대상 위치를 중심으로 범위 피해를 줘요. |
| Electric Shocker | 잠수부 주변의 물고기에게 피해를 주고 기절시켜요. |
| Vortex Cannon | 범위 안의 물고기를 끌어당기면서 지속 피해를 줘요. |

## 게임 설계

- **자동 사냥과 산소** — 물고기의 위치와 분포에 따라 잠수부의 이동 경로와 공격 범위가 달라져요. 산소 보충은 자동으로 처리하며, 코인 강화는 산소 소모량을 줄이고 영구 강화는 최대 산소량을 늘려요.
- **두 가지 성장 방식** — 일반 무기 강화는 공격력을 높이고, 진주를 사용하는 영구 강화는 이동 속도, 최대 산소량, 무기별 사거리·범위·쿨타임 등을 개선해요. 작살은 영구 강화를 통해 여러 대상을 관통할 수 있어요.
- **플레이 피드백** — 무기별 쿨타임, 피격 및 코인 획득 이펙트, 작살 반동과 장전 상태를 표시해요. 햅틱은 게임 시작 또는 마지막 입력 이후 2분 동안 활성화되고, 설정에서 끌 수 있어요.
- **조작과 진행 편의** — 강화 버튼을 길게 눌러 연속 강화할 수 있어요. 진행은 로컬에 자동 저장되며, 화면 UI는 모바일 Safe Area에 대응해요.

## 기술 설계

| 영역 | 구현 |
| --- | --- |
| 자동 플레이 | `PlayerFSM`의 `Move`, `Attack`, `Breathe` 상태를 대상과의 거리, 생존 여부, 남은 산소량에 따라 전환해요. |
| 밸런스 데이터 | 무기·물고기 스탯, 스테이지 구성, 무기 획득 순서별 비용, 환생 보상을 ScriptableObject로 관리해요. |
| 리소스·비동기 | 물고기, 투사체, 공격 이펙트를 풀링해요. Addressables 핸들의 해제 시점을 관리하고, UniTask와 `CancellationToken`으로 수명이 끝난 작업을 취소해요. |
| 공통 모듈 | Unity Package Manager로 팝업, 풀링·스프라이트 캐시, 공통 유틸리티와 햅틱 모듈을 불러와요. UI와 전투 연출에는 DOTween을 사용해요. |
| 검증 | Unity Test Framework의 Edit Mode 테스트에서 저장·복원과 성장 규칙을, Play Mode 테스트에서 맵 로딩·취소, 전투, 씬 전환을 확인해요. |

## 프로젝트 실행

1. Unity Hub에서 **Unity 6000.3.15f1**로 `IdleDiver/` 폴더를 열어요. 처음 열 때는 Unity Package Manager가 Git 의존성을 내려받을 수 있도록 Git이 설치되어 있고 인터넷에 연결되어 있어야 해요.
2. 패키지 임포트가 끝나면 `Assets/Scenes/Splash.unity`를 열고 Play를 눌러요. 초기화가 끝나면 `Main` 씬으로 전환돼요.
3. 테스트는 **Window → General → Test Runner**의 Edit Mode와 Play Mode 탭에서 각각 실행할 수 있어요.

## 프로젝트 구조

```text
IdleDiver/
├─ Assets/
│  ├─ AddressableAssetsData/    Addressables 설정과 에셋 그룹
│  ├─ Prefab/                  씬 오브젝트, 팝업, 풀링용 프리팹
│  ├─ Scenes/                  Splash, Main
│  ├─ Scriptable Objects/      스테이지, 무기, 물고기, 해금·환생 데이터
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
