# setup_checklist.md

## 기본 원칙
- 실행 순서는 `DB -> Backend -> Frontend`
- DB 작업은 `CHECKUP` 계정/스키마 기준으로 진행
- 프론트엔드는 WinForms 데모와 React 관리자 페이지를 병행 관리

## 1. DB
### 준비
- Oracle XE 실행
- DBeaver 접속 확인

### 실행 순서
1. `db/oracle/00_create_user.sql`
2. `db/oracle/01_schema.sql`
3. `db/oracle/02_sample_data.sql`
4. `db/oracle/03_function.sql`
5. `db/oracle/03_package.sql`
6. `db/oracle/04_test_queries.sql`

## 2. Backend
### 준비
- Java 17
- Maven

### 실행
- 경로: `backend/springboot-api`
- Spring Boot 실행
- Swagger 또는 HTTP 클라이언트로 API 확인

## 3. Frontend
### WinForms
- 경로: `frontend/winforms/HealthCheckClient.sln`
- 환경: Visual Studio 2022, .NET Framework 4.8
- 주요 화면
  - 접수 > 접수대기
  - 결과 > 결과조회

### React 관리자 페이지
- 경로: `frontend/hanaro-admin`
- 준비:
```bash
npm install
```
- 개발 서버:
```bash
npm run dev
```
- 기본 포트: `5174`

## 4. 문서 운영
- 기능 변경 시 `docs/context.md`, `docs/changelog.md` 우선 갱신
- 테스트 결과는 `docs/test_checklist.md`에 기록
- 구조/실행 변경은 `docs/setup_checklist.md`와 `README.md`에 반영
