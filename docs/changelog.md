# changelog.md

## 문서 운영 규칙
- 이후 기능 추가나 수정이 생기면 먼저 `docs/context.md`와 `docs/changelog.md`를 갱신한다.
- 테스트 결과는 `docs/test_checklist.md`에 누적한다.
- 구조/실행 순서 변경은 `docs/setup_checklist.md`에 반영한다.
- 요구사항 확장/축소는 `docs/requirements.md`에 반영한다.

## 2026-03-18
### 문서 체계 정비
- 현재 완료 상태를 기준으로 `context`, `requirements`, `setup_checklist`, `test_checklist`, `changelog` 문서를 전면 갱신
- 이후 작업을 md 문서 중심으로 누적 관리하도록 운영 규칙 명시

### DB 정비
- `MES` 공용 계정 대신 `CHECKUP` 전용 계정/스키마로 분리
- Oracle XE 기준 실행 스크립트 순서와 검증 기준 정리
- `FN_HC_STATUS_NAME` 함수 생성 완료 상태 반영
- `PKG_HANA_CHECKUP` 컴파일 및 테스트 완료 상태 반영
- 상태 변경 테스트와 DBeaver 검증 완료 내용 반영

### Backend 검증
- Eclipse에서 Spring Boot 프로젝트 실행 가능 상태 반영
- Swagger UI 접속 가능 상태 반영
- `GET /api/checkups` 정상 동작 반영
- `PUT /api/checkups/{id}/status` 정상 동작 반영
- Oracle DB 반영까지 확인된 핵심 API 검증 결과 반영

### Frontend 안정화
- WinForms 메인 화면 실행 가능 상태 반영
- 수검자 목록 조회, 그리드 바인딩, 상세 패널 표시 성공 반영
- 상태 변경 콤보 및 저장 버튼 동작 성공 반영
- 면접용 데모 가능한 조회/선택/상태 저장 흐름 확보 상태 반영

### 디버깅/정리
- DataGridView 바인딩 문제 해결 내용 반영
- DTO/JSON 필드명 불일치 해결 내용 반영
- `MainForm.cs`, `MainForm.Designer.cs`, `ApiClient.cs`, 모델 파일 정리 내용 반영
- 상세 API 실패 시 fallback 처리 반영
- `ExamItems`, `UpdateStatusRequest` 등 빌드 오류 해결 내용 반영

## 2026-03-17
- 프로젝트 구조를 `frontend / backend / db / docs`로 재정리
- WinForms(.NET Framework 4.8), Spring Boot, Oracle XE 기반 데모 초안 정비
- Swagger 테스트 문서 및 초기 작업 문서 추가
