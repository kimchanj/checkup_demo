# 하나의료재단 검진센터 데모

## 개요
면접 데모용 검진센터 시스템 샘플이다. 현재 저장소는 아래 4개 축으로 구성되어 있다.

- `frontend/winforms`: 실무형 접수/결과 데모 WinForms 클라이언트
- `frontend/hanaro-admin`: React + Vite 기반 관리자 페이지
- `backend/springboot-api`: Spring Boot REST API
- `db/oracle`: Oracle XE 스키마, 함수, 패키지, 샘플 데이터

## 현재 상태
- WinForms 클라이언트는 메인 메뉴 호스트 + 접수대기 화면 + 결과조회 화면으로 분리됨
- 접수대기 화면은 조회, 상세 조회, 상태 변경 저장까지 동작함
- 결과조회 화면은 목록, 기본정보, 검사 항목, 메모 조회까지 분리됨
- React 관리자 페이지 `frontend/hanaro-admin`가 추가됨

## 실행 순서
1. DB 스크립트 실행
2. Spring Boot API 실행
3. WinForms 또는 React 관리자 페이지 실행

## 프론트엔드 실행
### WinForms
- 솔루션: `frontend/winforms/HealthCheckClient.sln`
- 환경: Visual Studio 2022, .NET Framework 4.8

### React 관리자 페이지
- 경로: `frontend/hanaro-admin`
- 실행:
```bash
npm install
npm run dev
```
- 기본 개발 서버: `http://localhost:5174`

## 문서
- 현재 상태: `docs/context.md`
- 변경 이력: `docs/changelog.md`
- 실행/설치: `docs/setup_checklist.md`
- 테스트 체크리스트: `docs/test_checklist.md`
