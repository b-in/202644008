# 🗑️ RegCleaner

> **삭제된 프로그램의 레지스트리 잔여파일을 안전하게 정리하는 도구**

---

## 📌 개요

프로그램을 제거해도 Windows 레지스트리에는 관련 항목이 남을 수 있습니다.  
**RegCleaner**는 이런 고아 레지스트리 항목을 자동으로 탐지하고, 선택적으로 삭제할 수 있게 해줍니다.

---

## 🚀 사용 방법

### 1단계 — 실행
```
RegCleaner.exe 실행
```
> 💡 HKLM(시스템 전체) 레지스트리까지 정리하려면 **관리자 권한으로 실행**하는 것을 권장합니다.

---

### 2단계 — 탐색
- `🔍 탐색 시작` 버튼 클릭
- 자동으로 레지스트리 Uninstall 항목 전체 검사
- 실제 파일/폴더가 존재하지 않는 항목만 결과로 표시

---

### 3단계 — 선택
- 발견된 잔여 항목이 목록으로 표시됨
- 각 항목 옆 **체크박스**로 삭제 여부 개별 선택
- 상단 **전체 선택 / 해제** 버튼으로 한 번에 제어 가능
- 의심스러운 항목은 체크 해제 후 제외 가능

---

### 4단계 — 삭제
- `🗑 선택 항목 삭제` 버튼 클릭
- 확인 팝업에서 최종 승인
- 삭제 완료 후 성공/실패 결과 표시

---

## 🛡️ 안전 보호 기능

RegCleaner는 아래 항목을 **절대 건드리지 않습니다.**

| 보호 대상 | 예시 |
|-----------|------|
| Microsoft / Windows 시스템 | .NET, DirectX, Visual C++ 등 |
| 드라이버 / 펌웨어 | Intel, NVIDIA, Realtek 등 |
| 보안 소프트웨어 | Windows Defender, Kaspersky 등 |
| 주요 브라우저 | Chrome, Firefox, Edge |
| 시스템 레지스트리 키 | CLSID, SYSTEM, SAM, HARDWARE 등 |

---

## ⚠️ 주의사항

- 삭제 후 **되돌릴 수 없습니다.** 중요한 항목은 미리 체크 해제하세요.
- 이 프로그램은 **Windows 전용**입니다.
- 결과 화면에서 레지스트리 경로를 반드시 확인 후 삭제하세요.

---

## 📁 파일 구성

```
RegCleaner/
├── RegCleaner.exe     ← 실행 파일 (이것만 있으면 됩니다)
├── reg_cleaner.py     ← Python 소스 코드
├── build.bat          ← 빌드 스크립트
├── README.md          ← 기본 설명
└── GUIDE.md           ← 이 파일 (사용 가이드)
```

---

## 💻 개발 환경

| 항목 | 내용 |
|------|------|
| 언어 | Python 3.14 |
| UI | tkinter (Canvas 커스텀 체크박스) |
| 빌드 | PyInstaller 6.20 (`--onefile --windowed`) |
| 지원 OS | Windows 10 / 11 |

---

<div align="center">

Made with ❤️ · Windows Registry Cleaner

</div>
