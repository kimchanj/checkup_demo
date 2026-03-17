# setup_checklist.md

## 실행 원칙
- 실행 순서는 항상 `DB -> Backend -> Frontend`
- DB 작업은 `CHECKUP` 계정/스키마 기준으로 수행한다.
- 구조는 `frontend / backend / db / docs`를 유지한다.

## 1. DB
### 1-1. 준비
- Docker Desktop 또는 Oracle XE 실행 환경 준비
- Oracle XE 서비스 확인
- DBeaver 접속 확인
- 서비스명 예시: `XEPDB1`

### 1-2. 스크립트 실행 순서
- SYS 또는 관리자 권한으로 `db/oracle/00_create_user.sql` 실행
- 이후 `CHECKUP` 계정으로 접속
- `db/oracle/01_schema.sql` 실행
- `db/oracle/02_sample_data.sql` 실행
- `db/oracle/03_function.sql` 실행
- `db/oracle/03_package.sql` 실행
- `db/oracle/04_test_queries.sql` 실행

### 1-3. 확인 항목
- `CHECKUP` 계정 생성 여부 확인
- 테이블/시퀀스/샘플데이터 생성 여부 확인
- `FN_HC_STATUS_NAME` 생성 여부 확인
- `PKG_HANA_CHECKUP` 컴파일 성공 여부 확인
- 상태 변경 테스트 쿼리와 DBeaver 검증 완료 여부 확인

## 2. Backend
### 2-1. 준비
- `backend/springboot-api` 프로젝트 열기
- Eclipse 또는 필요 시 VS Code 사용
- Java 17 확인
- Maven 의존성 로드 확인

### 2-2. 실행
- Spring Boot 애플리케이션 실행
- Swagger UI 접속 확인
- 핵심 API 호출 확인
  - `GET /api/checkups`
  - `PUT /api/checkups/{id}/status`

### 2-3. 확인 항목
- 애플리케이션 기동 성공
- Swagger UI 응답 확인
- 상태 변경 후 Oracle DB 반영 확인

## 3. Frontend
### 3-1. 준비
- `frontend/winforms/HealthCheckClient.sln` 열기
- Visual Studio 2022 사용
- .NET Framework 4.8 개발 환경 확인

### 3-2. 실행
- 솔루션 빌드
- WinForms 메인 화면 실행
- 수검자 목록 조회
- 행 선택 후 상세 패널 표시 확인
- 상태 변경 콤보 선택 및 저장 실행

### 3-3. 확인 항목
- 목록 조회 성공
- 그리드 바인딩 정상
- 상세 패널 표시 정상
- 상태 저장 성공
- 상세 API 실패 시 fallback 동작 확인

## 문서 운영 규칙
- 실행 절차나 선행 조건이 바뀌면 본 문서를 먼저 갱신한다.
- 기능 변경 이력은 `docs/changelog.md`, 현재 상태는 `docs/context.md`와 함께 맞춰서 관리한다.
