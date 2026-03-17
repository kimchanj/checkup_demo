# requirements.md

## 1. 목표 범위
- 본 프로젝트는 검진센터 접수/진행 상태를 데모 가능한 수준으로 구현하고, 이후 확장 작업도 문서 기준으로 누적 관리하는 것을 목표로 한다.
- 프로젝트 구조는 항상 `frontend / backend / db / docs`를 유지한다.

## 2. 현재 구현 완료 범위
### 2-1. 최소 면접 데모 범위
- 완료
- WinForms 메인 화면 실행 가능
- 수검자 목록 조회 가능
- 그리드 선택 시 우측 상세 패널 표시 가능
- 상태 변경 콤보 선택 및 저장 가능
- 백엔드 API와 Oracle DB 반영까지 확인 완료

### 2-2. DB 완료 범위
- 완료
- `CHECKUP` 전용 계정/스키마 분리
- Oracle XE 기준 초기화/스키마/샘플데이터/함수/패키지/테스트 쿼리 스크립트 실행 가능
- `FN_HC_STATUS_NAME` 생성 완료
- `PKG_HANA_CHECKUP` 컴파일 및 테스트 완료
- DBeaver 기준 상태 변경 검증 완료

### 2-3. Backend 완료 범위
- 완료
- Spring Boot, Java 17 기반 REST API 실행 가능
- Swagger UI 접속 가능
- `GET /api/checkups` 정상 동작
- `PUT /api/checkups/{id}/status` 정상 동작
- Oracle DB 반영 확인 완료

### 2-4. Frontend 완료 범위
- 완료
- DataGridView 바인딩 문제 해결
- DTO/JSON 필드명 불일치 해결
- `MainForm.cs`, `MainForm.Designer.cs`, `ApiClient.cs`, 모델 파일 정리 완료
- 상세 API 실패 시 fallback 처리 반영
- `ExamItems`, `UpdateStatusRequest` 관련 빌드 오류 해결 완료

## 3. 남은 확장 범위
### 3-1. 기능 확장
- 검사항목 상세 조회 및 표시 강화
- 수검자 등록/예약 등록 기능 확장
- 상태 이력 조회 및 저장
- 검색 조건 고도화

### 3-2. 구조 고도화
- 상태 코드/공통 코드 관리 체계 정리
- 프론트엔드 화면 컴포넌트 역할 분리
- 백엔드 예외 처리/응답 모델 표준화
- 테스트 시나리오 자동화 가능성 검토

### 3-3. 운영성 보강
- 데모 시나리오별 샘플 데이터 확장
- 로그/감사 추적 포인트 정리
- 배포 및 실행 절차 표준화

## 4. 비기능 요구사항
- 실행 순서는 항상 `DB -> Backend -> Frontend`
- 문서는 실제 구현 상태와 함께 관리한다.
- 핵심 API와 데모 흐름은 면접 시연 기준으로 안정적으로 재현 가능해야 한다.
- CHECKUP 계정과 스키마를 기준으로 DB 작업을 진행한다.

## 5. 문서 반영 규칙
- 기능 추가/수정 시 `docs/context.md`와 `docs/changelog.md`를 먼저 갱신한다.
- 테스트 완료 내역은 `docs/test_checklist.md`에 누적한다.
- 실행 방법이나 구조 변경은 `docs/setup_checklist.md`에 반영한다.
- 요구사항 변경은 본 문서에 즉시 반영한다.
