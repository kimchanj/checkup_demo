# DB - Oracle XE / DBeaver

## 권장 환경
- Docker Desktop + Oracle XE 컨테이너
- DBeaver

## 실행 순서
1. `00_create_user.sql` - SYSTEM 또는 SYS 계정으로 실행
2. CHECKUP 계정으로 재접속
3. `01_schema.sql`
4. `02_sample_data.sql`
5. `03_package.sql`
6. `04_test_queries.sql`

## 권장 접속 정보
- Host: `localhost`
- Port: `1521`
- Service name: `XEPDB1`
- User: `CHECKUP`
- Password: `checkup1234`

## 확인 포인트
- `CHECKUP` 스키마에 `HC_CHECKUP_RESERVATION` 데이터가 들어갔는지 확인
- `PKG_HANA_CHECKUP` 패키지가 생성됐는지 확인
- 백엔드 실행 전 SQL 테스트가 끝나야 한다.
