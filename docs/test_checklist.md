# test_checklist.md

## 2026-03-18 검증 결과

### DB / Backend
- [x] `GET /api/checkups` 호출 가능
- [x] `GET /api/checkups/{id}` 호출 가능
- [x] `PUT /api/checkups/{id}/status` 호출 가능
- [x] 상태 변경 결과가 DB에 반영되는 흐름 확인

### WinForms 스프린트 1
- [x] 앱 첫 실행 시 최대화 확인
- [x] 상단 메뉴 hover 시 세로 드롭다운 노출 확인
- [x] 접수대기 조회 화면 표시 확인
- [x] 목록 선택 시 상세 정보 표시 확인
- [x] 상태 변경 저장 동작 확인

### WinForms 스프린트 2
- [x] `ReceptionQueueControl` 화면 분리 후 기존 조회 기능 유지 확인
- [x] `ResultSearchControl` 화면 분리 후 결과조회 메뉴 전환 확인
- [x] 접수/결과 화면이 메뉴 기준으로 독립 전환되는지 확인
- [x] `MainForm`가 화면 호스트 역할만 수행하도록 구조 분리 확인
- [x] 접수 상세 레이아웃 조정 후 컴파일 확인

### React 관리자 페이지
- [x] `frontend/hanaro-admin` 프로젝트 디렉터리 추가 확인
- [x] `package.json` 기준 Vite 실행 스크립트 확인
- [x] 예약/접수 조회 중심 관리자 화면 구현 파일 존재 확인

### 컴파일 검증
- [x] `dotnet msbuild frontend\\winforms\\HealthCheckClient\\HealthCheckClient.csproj /t:Compile /p:Configuration=Debug`

## 비고
- WinForms 전체 `Build`는 현재 환경에서 .NET Framework 리소스 생성 제약이 있어 `Compile` 기준으로 확인했다.
- React 관리자 페이지는 사용자 작업분을 기준으로 존재 여부와 실행 구성만 문서에 반영했다.
