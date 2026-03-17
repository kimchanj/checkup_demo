# context.md

## 프로젝트 개요
- 프로젝트명: HANA 검진센터 데모
- 목적: 면접/시연용으로 조회, 선택, 상태 저장 흐름이 동작하는 검진센터 업무 데모를 안정화하고 이후 확장 작업도 문서 중심으로 누적 관리한다.
- 표준 구조: `frontend / backend / db / docs`

## 현재 프로젝트 상태
### Frontend
- WinForms
- Visual Studio 2022
- .NET Framework 4.8
- 메인 화면 실행 가능
- 수검자 목록 조회, 그리드 바인딩, 행 선택 시 상세 패널 표시 가능
- 상태 변경 콤보와 저장 버튼 동작 가능
- 현재 기준으로 면접용 데모 가능한 조회/선택/상태 저장 흐름 확보

### Backend
- Spring Boot
- Java 17
- REST API
- Swagger UI 접속 가능
- Eclipse에서 실행 가능
- 핵심 API 검증 완료
  - `GET /api/checkups`
  - `PUT /api/checkups/{id}/status`
- 상태 변경 결과가 Oracle DB까지 반영되는 것 확인 완료

### DB
- Oracle XE
- DBeaver 검증 완료
- `CHECKUP` 전용 계정/스키마로 분리 완료
- 실행 가능 스크립트
  - `db/oracle/00_create_user.sql`
  - `db/oracle/01_schema.sql`
  - `db/oracle/02_sample_data.sql`
  - `db/oracle/03_function.sql`
  - `db/oracle/03_package.sql`
  - `db/oracle/04_test_queries.sql`
- `FN_HC_STATUS_NAME` 함수 생성 완료
- `PKG_HANA_CHECKUP` 패키지 컴파일 및 테스트 완료
- 상태 변경 테스트와 DBeaver 검증 완료

### Docs
- 운영 문서 기준 파일
  - `docs/context.md`
  - `docs/requirements.md`
  - `docs/setup_checklist.md`
  - `docs/test_checklist.md`
  - `docs/changelog.md`
- 현재 상태, 요구사항, 실행 순서, 테스트 결과, 변경 이력을 문서 중심으로 누적 관리하도록 정리 완료

## 완료 범위 요약
- DB 스키마를 `MES` 공용 계정에서 `CHECKUP` 전용 계정으로 분리
- Oracle 함수/패키지 정비 및 실행 검증 완료
- Spring Boot 핵심 API 실행 및 Swagger 검증 완료
- WinForms 메인 화면에서 목록 조회, 상세 표시, 상태 저장 흐름 확보
- 프론트엔드 바인딩/모델/빌드 오류와 fallback 처리 정리 완료

## 다음 작업 우선순위
1. 검사항목 상세 조회/표시 화면 확장
2. 상태 이력 관리와 감사용 로그 구조 보강
3. 공통코드화와 검색 조건 확장으로 데모 완성도 향상

## 문서 운영 규칙
- 이후 기능 추가나 수정이 생기면 먼저 `docs/context.md`와 `docs/changelog.md`를 갱신한다.
- 테스트 결과는 `docs/test_checklist.md`에 누적한다.
- 구조 또는 실행 순서 변경은 `docs/setup_checklist.md`에 반영한다.
- 요구사항 확장 또는 축소는 `docs/requirements.md`에 반영한다.
- 모든 작업은 문서 점검 후 시작하고, 문서와 실제 구현 상태가 어긋나지 않도록 유지한다.
