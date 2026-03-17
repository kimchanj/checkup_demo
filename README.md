# 하나의료재단 검진센터 면접 데모 팩

## 목표
검진센터 접수 운영 시나리오를 기준으로 다음 3계층 데모를 재현한다.

- 프론트: WinForms (`VS2022 + .NET Framework 4.8`)
- 백엔드: Spring Boot REST API (`Eclipse 또는 VS Code`, Swagger 포함)
- DB: Oracle XE (`Docker + DBeaver`)

## 작업 순서
1. `db/oracle` 스크립트 실행
2. `backend/springboot-api` 실행 후 Swagger/API 테스트
3. `frontend/winforms/HealthCheckClient.sln` 실행

## 디렉터리 구조
- `frontend/winforms` : VS2022에서 여는 WinForms 솔루션
- `backend/springboot-api` : Eclipse/VS Code에서 여는 Maven 프로젝트
- `db/oracle` : 사용자/테이블/샘플데이터/패키지 스크립트
- `docs` : 요구사항, 컨텍스트, 테스트체크리스트, Codex 프롬프트, 스프린트 문서

## 핵심 시연 흐름
1. DBeaver로 샘플 데이터 확인
2. Swagger에서 `/api/checkups` 조회
3. WinForms에서 접수대기 조회
4. 상세 조회
5. 상태 변경 저장

## VS Code + Codex 확장 개발 원칙
- 루트 폴더 전체를 VS Code로 연다.
- 레이어별로 명확히 분리해서 수정한다.
- 수정 우선순위는 항상 `DB -> Backend -> Frontend` 순으로 유지한다.
- 각 스프린트 종료 시 `docs/context.md`, `docs/changelog.md`, `docs/tests/*`를 갱신한다.
