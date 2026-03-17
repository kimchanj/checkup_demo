# test_checklist.md

## 테스트 운영 규칙
- 테스트 결과는 본 문서에 누적 기록한다.
- 기능 추가/수정 후 `docs/context.md`, `docs/changelog.md`와 함께 정합성을 맞춘다.

## 2026-03-18 검증 결과

### 1. DB / DBeaver
- [x] `CHECKUP` 전용 계정/스키마 분리 확인
- [x] `db/oracle/00_create_user.sql` 실행 가능 확인
- [x] `db/oracle/01_schema.sql` 실행 가능 확인
- [x] `db/oracle/02_sample_data.sql` 실행 가능 확인
- [x] `db/oracle/03_function.sql` 실행 가능 확인
- [x] `db/oracle/03_package.sql` 실행 가능 확인
- [x] `db/oracle/04_test_queries.sql` 실행 가능 확인
- [x] `FN_HC_STATUS_NAME` 생성 확인
- [x] `PKG_HANA_CHECKUP` 컴파일 및 테스트 완료 확인
- [x] 상태 변경 테스트 및 DBeaver 검증 완료

### 2. Backend / Swagger
- [x] Eclipse에서 Spring Boot 프로젝트 실행 가능
- [x] Swagger UI 접속 가능
- [x] `GET /api/checkups` 정상 응답 확인
- [x] `PUT /api/checkups/{id}/status` 정상 응답 확인
- [x] 상태 변경 결과 Oracle DB 반영 확인

### 3. Frontend / WinForms
- [x] WinForms 메인 화면 실행 가능
- [x] 수검자 목록 조회 성공
- [x] DataGridView 바인딩 성공
- [x] 행 선택 시 우측 상세 패널 표시 성공
- [x] 상태 변경 콤보 및 저장 버튼 동작 성공
- [x] 상세 API 실패 시 fallback 처리 동작 확인
- [x] 면접용 데모 가능한 조회/선택/상태 저장 흐름 확보

### 4. 디버깅 및 안정화
- [x] DataGridView 바인딩 문제 해결 확인
- [x] DTO/JSON 필드명 불일치 해결 확인
- [x] `MainForm.cs`, `MainForm.Designer.cs`, `ApiClient.cs`, 모델 파일 정리 반영 확인
- [x] `ExamItems`, `UpdateStatusRequest` 관련 빌드 오류 해결 확인

## 대표 성공 시나리오
1. DBeaver에서 `CHECKUP` 계정으로 스키마와 패키지 구성을 확인한다.
2. Swagger에서 `GET /api/checkups` 호출로 목록을 조회한다.
3. WinForms에서 목록을 불러오고 특정 행을 선택해 상세 패널을 확인한다.
4. WinForms에서 상태를 변경하고 저장한다.
5. Swagger 또는 DBeaver에서 변경 결과가 Oracle DB에 반영되었는지 확인한다.
