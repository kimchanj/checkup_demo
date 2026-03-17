# Backend - Spring Boot REST API

## 기술 스택
- Java 17
- Spring Boot 3.x
- Spring JDBC
- Oracle XE
- Swagger UI (`/swagger-ui.html`)

## Eclipse에서 여는 방법
1. Eclipse 실행
2. `File > Import > Maven > Existing Maven Projects`
3. `backend/springboot-api` 폴더 선택
4. Maven Update 실행
5. `HealthcheckApiApplication.java` 실행

## VS Code / Codex에서 여는 방법
- 루트 폴더 전체를 VS Code로 연다.
- 백엔드 작업은 `backend/springboot-api` 기준으로 진행한다.
- 실행 명령:
  ```bash
  mvn clean spring-boot:run
  ```

## 실행 후 확인
- Swagger UI: `http://localhost:8080/swagger-ui.html`
- OpenAPI JSON: `http://localhost:8080/v3/api-docs`
- API 기본 조회: `http://localhost:8080/api/checkups`

## 주의
- Oracle XE와 CHECKUP 계정/테이블이 먼저 준비되어 있어야 한다.
- 순서는 반드시 `DB 세팅 -> API 실행/테스트 -> WinForms 실행`이다.
