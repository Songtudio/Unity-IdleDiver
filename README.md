# 🤿 IdleDiver

<img width="288" height="515" alt="스크린샷 2026-12-15 오후 3 59 03" src="https://github.com/user-attachments/assets/9d72cef0-8ff1-41b2-a3f1-c3897b0edc3a" />
<img width="289" height="511" alt="스크린샷 2026-12-15 오후 3 58 54" src="https://github.com/user-attachments/assets/7272fb9e-d33c-4bd7-a732-7f5200220c7e" />

2D 수중 탐험 방치형 게임.

물고기를 자동으로 포획해 재화를 모으고, 장비 강화와 새 무기 획득을 통해 다음 스테이지 공략.

5개 스테이지, 물고기 3종, 무기 4종, 영구 강화 6종.

<br/>

## 💡 기획 의도

- **두 가지 성장 루프** — 코인으로 장비를 강화해 다음 스테이지 공략. 환생과 영구 강화로 다음 회차의 성장 가속.
- **자동 사냥의 보는 재미** — 움직이는 물고기를 추적하는 수중 탐험 테마. 물고기 분포와 무기별 공격 방식에 따라 이동 경로와 전투 양상 변화.
- **프로토타입 범위** — 짧은 플레이 안에 무기 선택, 첫 환생, 영구 강화 체험.

<br/>

## 🎮 플레이 흐름

- 기본 무기인 작살로 물고기를 포획해 코인(Coin) 획득.
- 코인으로 장비를 강화하거나 무작위로 제시되는 미보유 무기 후보 최대 2종 중 하나 선택.
- 스테이지 내 물고기를 모두 포획하면 다음 스테이지로 이동.
- 3스테이지 클리어 후 환생 가능. 더 높은 스테이지를 클리어할수록 더 많은 진주(Pearl) 획득. 환생 시 코인, 무기 획득 및 강화 상태, 스테이지 진행도 초기화. 진주와 영구 강화 유지.

| 무기 | 공격 방식 |
| --- | --- |
| Harpoon | 대상을 향해 직선으로 작살 발사 |
| Fishing Net | 대상 위치를 중심으로 범위 피해 |
| Electric Shocker | 잠수부 주변 물고기에게 피해 및 기절 효과 |
| Vortex Cannon | 범위 내 물고기를 끌어당기며 지속 피해 |

<br/>

## 🧭 게임 설계

- **무기 선택과 회차별 성장**\
  획득 순서에 따라 무기 공격력과 강화 비용 변동. 같은 무기 조합에서도 회차별 성장 경로 변화.
- **환생 시점과 영구 강화**\
  영구 강화를 앞당기는 조기 환생과 더 많은 진주를 위한 추가 스테이지 공략 사이의 선택. 일반 무기 강화로 공격력 증가. 영구 강화로 이동 속도·최대 산소량·무기 성능 개선. 기본 작살은 단일 대상 공격에서 다중 관통 공격으로 확장.
- **사냥 효율에 영향을 주는 산소**\
  가까운 산소통에서 자동 보충 후 사냥 재개. 코인 강화로 산소 소모량 감소, 영구 강화로 최대 산소량 증가.
- **플레이 상황에 맞춘 피드백**\
  무기별 쿨타임, 작살 반동·장전 상태, 피격 및 코인 획득 이펙트 표시. 게임 시작 또는 마지막 입력 후 2분간 햅틱 활성화로 방치 중 반복 진동 감소. 설정에서 햅틱 비활성화 가능.
- **조작과 진행 편의**\
  강화 버튼을 길게 눌러 연속 강화. 진행도 로컬 자동 저장 및 모바일 Safe Area 대응.

<br/>

## 🛠️ 기술 설계

| 영역 | 구현 |
| --- | --- |
| 자동 플레이 | `PlayerFSM`에서 대상과의 거리, 생존 여부, 남은 산소량에 따라 `Move`, `Attack`, `Breathe` 상태 전환 |
| 밸런스 데이터 | 기획 데이터를 ScriptableObject로 분리해 코드 수정 없이 밸런스를 조정. `UnlockData`에서 획득 순서별 무기 공격력 배율과 비용을, `RebirthData`에서 환생 보상과 영구 강화값을 관리 |
| 리소스 및 비동기 | 물고기, 투사체, 공격 이펙트 풀링. 새 맵 적용이 성공하면 이전 Addressables 핸들을 해제하고, 실패하면 기존 핸들을 유지한 채 새 핸들을 해제. UniTask와 `CancellationToken`으로 수명이 끝난 비동기 작업 취소 |
| 공통 모듈 | 직접 개발한 [팝업](https://github.com/Songtudio/Module-Popup), [풀링·스프라이트 캐시](https://github.com/Songtudio/Module-Resources), [공통 유틸리티](https://github.com/Songtudio/Module-Utilities), [햅틱](https://github.com/Songtudio/Module-Haptic) 패키지를 Unity Package Manager로 통합. 햅틱 패키지는 Nice Vibrations를 래핑하고, UI 및 전투 연출에는 DOTween 사용 |

**AI 협업 규칙** · [AGENTS.md](./AGENTS.md)에 작업 범위, 공통 패키지 재사용, UniTask 취소 및 Addressables 핸들 해제 기준 명시.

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
│  │  └─ Popup/, Rebirth/, UI/ 팝업, 영구 강화, HUD
│  └─ Texture/                 배경, 캐릭터, 무기, 이펙트, UI 스프라이트
├─ Packages/                  Unity 패키지 설정
└─ ProjectSettings/           Unity 버전 및 프로젝트 설정
```
