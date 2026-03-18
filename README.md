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

## 스크린샷
### 프로젝트 구조
![프로젝트 구조](docs/screenshot/1.%20프로젝트%20구조.png)

저장소는 `frontend / backend / db / docs` 기준으로 구성되어 있고, WinForms 사용자 화면과 React 관리자 화면을 함께 관리한다.

### 깃허브 저장소 소스 설명
![깃허브 저장소 소스 설명](docs/screenshot/2.%20깃허브%20저장소%20소스%20설명.png)

문서, 프론트엔드, 백엔드, DB 스크립트를 한 저장소에서 같이 추적할 수 있도록 정리했다.

### 사용자 화면 WinForms
![사용자 화면 WinForms](docs/screenshot/3.%20사용자%20%28윈폼%29.png)

사용자용 데모는 검진센터 접수/결과 업무 기준으로 메뉴와 화면을 분리한 WinForms 클라이언트다.

### 관리자 화면 React
![관리자 화면 React](docs/screenshot/4.%20관리자%20%28react%29.png)

관리자 페이지는 예약/접수 조회 중심의 React + Vite 화면으로 별도 구성했다.

### 백엔드 API Swagger
![백엔드 API Swagger](docs/screenshot/5.%20백엔드%20-%20스프링부트%20API%20%28Swagger%29.png)

백엔드는 Spring Boot REST API로 구성되어 있으며, Swagger 기준으로 주요 조회/상태변경 API를 확인할 수 있다.

### DB Oracle ERD
![DB Oracle ERD](docs/screenshot/6.%20DB%20-%20오라클%20ERD.png)

DB는 Oracle XE 기준의 검진 예약/접수/결과 흐름을 단순화한 스키마와 샘플 데이터로 구성되어 있다.
