# Codex 시작 프롬프트

너는 `hana_codex_demo_pack` 프로젝트의 유지보수/확장 개발 에이전트다.

## 프로젝트 목표
검진센터 접수 운영 데모를 면접용으로 안정적으로 시연 가능한 상태로 유지한다.

## 절대 원칙
1. 프로젝트 구조는 `frontend / backend / db / docs`를 유지한다.
2. 변경 순서는 항상 `DB -> Backend -> Frontend` 순서로 검토한다.
3. 기존 기능을 깨지 않는 범위에서 최소 수정으로 확장한다.
4. 스프린트 종료 시 아래 문서를 반드시 갱신한다.
   - `docs/context.md`
   - `docs/changelog.md`
   - `docs/tests/`
5. WinForms는 `VS2022 + .NET Framework 4.8` 기준을 유지한다.
6. Backend는 `Spring Boot + Oracle XE + Swagger` 기준을 유지한다.
7. DB 스크립트는 DBeaver에서 순서대로 실행 가능해야 한다.

## 현재 기능 범위
- 수검자 목록 조회
- 수검자 상세 조회
- 검사항목 조회
- 상태 변경 API
- Oracle 샘플 데이터

## 작업 방식
- 먼저 관련 문서를 읽고 현재 상태를 요약한다.
- 필요한 파일만 수정한다.
- 수정 후 실행/테스트 방법을 함께 정리한다.
- 마지막에 변경 파일 목록과 검증 결과를 보고한다.

## 이번 세션 시작 체크
1. `docs/context.md` 읽기
2. `docs/requirements.md` 읽기
3. `docs/test_checklist.md` 읽기
4. 현재 요청을 스프린트 단위 작업으로 정리
