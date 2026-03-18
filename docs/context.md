# context.md

## 프로젝트 개요
- 프로젝트명: 하나의료재단 검진센터 데모
- 목적: 검진센터 예약, 접수, 결과 업무를 면접 데모 수준으로 시연하고 단계별 확장 이력을 문서화한다.
- 구조: `frontend / backend / db / docs`

## 현재 구성
### Frontend
- WinForms
  - .NET Framework 4.8
  - 메인 폼은 메뉴와 화면 호스트 역할만 담당
  - `ReceptionQueueControl`로 접수대기 화면 분리
  - `ResultSearchControl`로 결과조회 화면 분리
  - `PlaceholderControl`로 더미 메뉴 화면 공통 처리
- React 관리자 페이지
  - 경로: `frontend/hanaro-admin`
  - React + Vite 기반
  - 현재 구현 화면: 예약/접수 조회 중심 관리자 UI

### Backend
- Spring Boot
- Java 17
- REST API
- 주요 API
  - `GET /api/checkups`
  - `GET /api/checkups/{id}`
  - `PUT /api/checkups/{id}/status`

### DB
- Oracle XE
- `CHECKUP` 전용 계정/스키마 기준
- 함수/패키지/샘플 데이터 포함

## WinForms 작업 반영 내용
### 스프린트 1
- 별도 브랜치 `feature/ui-sprint-01-shell`에서 작업 시작
- 메인 셸을 업무형 상단 메뉴 구조로 재구성
- 첫 실행 시 최대화
- 화면 공백이 남지 않도록 Dock 기반 재배치
- 접수대기 화면을 기본 WinForms 스타일로 정리

### 스프린트 2
- 접수 화면과 결과 화면 분리
- `MainForm`은 화면 호스트로 단순화
- 접수 메뉴
  - `접수대기`: 조회, 선택, 상세, 상태저장
  - `문진확인`, `수검자확인`: 더미 화면
- 결과 메뉴
  - `결과조회`: 목록, 기본정보, 검사 항목, 메모 조회
  - `결과입력`, `판정현황`: 더미 화면
- 접수 상세 레이아웃 미세 조정
  - 고객정보 행 높이 축소
  - 메모 영역 높이 축소
  - 상태 콤보/저장 버튼 정렬 보정

## 다음 작업 후보
1. 결과입력 화면 신규 구현
2. 접수/결과 공통 코드 및 검색조건 공통화
3. React 관리자 페이지와 백엔드 연계 범위 정의
4. 문서 및 테스트 시나리오 정교화
