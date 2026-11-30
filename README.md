# GameChangers

> 스파르타게임즈 게임체인저스 1기 과제입니다. <br>
> 송광식 - 클라이언트 개발자 <br>
<br/>

<img width="340" height="605" alt="1" src="https://github.com/user-attachments/assets/23bd3197-bdf7-4586-a96c-c202255436a3" /> <img width="340" height="603" alt="2" src="https://github.com/user-attachments/assets/ff130ebd-39e1-4bcd-8bf9-095d91cd53f9" /> 

<br/>
<br/>


## 📦 빌드 및 소개서 다운로드 링크

https://docs.google.com/forms/d/e/1FAIpQLSdw0N858RoaQIG9BvxaGMgbcUzVATRZMfwOGEMMlGySXzrSqw/viewform


<br/>
<br/>

## 🗂️ 주요 디렉터리

```text
GameChangers/
└─ Assets/
   ├─ Prefab/                씬 객체와 풀에서 사용하는 프리팹
   ├─ Scenes/                Splash와 Main 씬
   ├─ Scriptable Objects/    맵, 물고기, 무기, 환생 설정 에셋
   ├─ Texture/               배경, 물고기, 무기, UI 스프라이트
   └─ Scripts/
      ├─ GameManager.cs      초기화, 스테이지 전환과 런 재시작
      ├─ SaveManager.cs      로컬 저장과 복원, 진행 상태 갱신
      ├─ Animation/          수영 모션과 이동 방향 표현
      ├─ Common/             에셋 로딩, 햅틱과 풀링 이펙트 공통 코드
      ├─ Fish/               물고기 상태와 피격 이펙트
      ├─ Map/                맵 로딩과 스테이지 객체 관리
      ├─ Player/             플레이어 상태 전이, 장비 목록과 저장 데이터
      ├─ Popup/              무기 선택, 설정과 환생 팝업
      ├─ Rebirth/            환생과 영구 업그레이드
      ├─ Scene/              씬 로딩과 메인 화면 진입 처리
      ├─ Tests/              테스트 어셈블리
      │  ├─ EditMode/        저장과 진행 상태 테스트
      │  └─ PlayMode/        맵 로딩, 전투와 씬 연동 테스트
      ├─ UI/                 HUD, 무기 목록과 입력 처리
      └─ Weapon/             무기별 공격, 투사체와 공격 이펙트
```
