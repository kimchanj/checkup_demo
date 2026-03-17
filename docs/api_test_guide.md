# API 테스트 가이드

## Swagger
Spring Boot 실행 후 아래 주소 접속
- `http://localhost:8080/swagger-ui.html`

## curl 예시
```bash
curl http://localhost:8080/api/checkups
curl "http://localhost:8080/api/checkups?patientName=김"
curl http://localhost:8080/api/checkups/1001
curl -X PUT http://localhost:8080/api/checkups/1001/status \
  -H "Content-Type: application/json" \
  -d '{"statusCode":"RECV"}'
```

## VS Code REST Client
- `backend/springboot-api/api-test.http` 파일 실행
