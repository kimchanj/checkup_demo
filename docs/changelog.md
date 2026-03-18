# changelog.md

## 2026-03-18

### 브랜치 전략
- UI 개편 작업을 별도 브랜치 `feature/ui-sprint-01-shell`에서 진행

### WinForms 스프린트 1
- 메인 폼을 실무형 상단 메뉴 구조로 개편
- 첫 실행 최대화 적용
- 빈 공간이 남지 않도록 Dock/TableLayout 기반 재배치
- 탑 메뉴 hover 시 세로 드롭다운 메뉴 노출
- 접수대기 화면을 기본 WinForms 스타일로 정리

### WinForms 스프린트 2
- `MainForm`를 메뉴/화면 호스트 전용으로 단순화
- `ReceptionQueueControl` 추가
  - 접수대기 조회 화면 분리
  - 목록 조회, 상세 조회, 상태 저장 연결 유지
- `ResultSearchControl` 추가
  - 결과조회 화면 분리
  - 결과 대상 목록, 기본정보, 검사 항목, 메모 조회 구성
- `PlaceholderControl` 추가
  - 더미 메뉴 화면 공통 처리
- 접수 상세 레이아웃 보정
  - 고객정보 여백 축소
  - 메모 영역 높이 축소
  - 상태 콤보와 저장 버튼 정렬 보정

### React 관리자 페이지 추가
- `frontend/hanaro-admin` 추가
- React + Vite 기반 관리자 페이지 초기 구현 반영
- 현재 화면: 예약/접수 조회 중심 관리자 UI

### 문서 정리
- `README.md` 재정리
- `docs/context.md` 갱신
- `docs/setup_checklist.md` 갱신
- `docs/test_checklist.md` 갱신
- `frontend/hanaro-admin/README.md` 작성
- `docs/screenshot` 이미지와 README 스크린샷 섹션 추가
