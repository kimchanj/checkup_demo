package com.example.healthcheck.service;

import com.example.healthcheck.dto.CheckupDetailDto;
import com.example.healthcheck.dto.CheckupSummaryDto;
import org.springframework.jdbc.core.JdbcTemplate;
import org.springframework.jdbc.core.RowMapper;
import org.springframework.stereotype.Service;

import java.sql.ResultSet;
import java.sql.SQLException;
import java.sql.Timestamp;
import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.Map;

@Service
public class CheckupService {
    private final JdbcTemplate jdbcTemplate;

    private static final DateTimeFormatter DATE_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd");
    private static final DateTimeFormatter DATETIME_FMT = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm");

    public CheckupService(JdbcTemplate jdbcTemplate) {
        this.jdbcTemplate = jdbcTemplate;
    }

    public List<CheckupSummaryDto> getCheckups(String patientName, String statusCode) {
        String sql = """
                SELECT r.CHECKUP_ID,
                       r.RESERVATION_NO,
                       r.PATIENT_NAME,
                       r.BIRTH_DATE,
                       r.PHONE_NO,
                       r.RESERVATION_DT,
                       r.EXAM_TYPE,
                       r.STATUS_CODE,
                       FN_HC_STATUS_NAME(r.STATUS_CODE) AS STATUS_NAME,
                       r.DOCTOR_NAME
                  FROM HC_CHECKUP_RESERVATION r
                 WHERE (? IS NULL OR ? = '' OR r.PATIENT_NAME LIKE '%' || ? || '%')
                   AND (? IS NULL OR ? = '' OR r.STATUS_CODE = ?)
                 ORDER BY r.RESERVATION_DT, r.CHECKUP_ID
                """;

        return jdbcTemplate.query(sql, summaryMapper(),
                patientName, patientName, patientName,
                statusCode, statusCode, statusCode);
    }

    public CheckupDetailDto getCheckup(Long id) {
        String sql = """
                SELECT r.CHECKUP_ID,
                       r.RESERVATION_NO,
                       r.PATIENT_NAME,
                       r.GENDER,
                       r.BIRTH_DATE,
                       r.PHONE_NO,
                       r.RESERVATION_DT,
                       r.EXAM_TYPE,
                       r.STATUS_CODE,
                       FN_HC_STATUS_NAME(r.STATUS_CODE) AS STATUS_NAME,
                       r.DOCTOR_NAME,
                       r.MEMO
                  FROM HC_CHECKUP_RESERVATION r
                 WHERE r.CHECKUP_ID = ?
                """;

        CheckupDetailDto base = jdbcTemplate.queryForObject(sql, detailMapper(), id);
        if (base == null) {
            throw new IllegalArgumentException("수검자 상세 데이터가 없습니다. id=" + id);
        }

        List<String> examItems = jdbcTemplate.query(
                "SELECT ITEM_NAME FROM HC_CHECKUP_ITEM WHERE CHECKUP_ID = ? ORDER BY ITEM_ORDER, ITEM_ID",
                (rs, rowNum) -> rs.getString("ITEM_NAME"),
                id
        );

        return new CheckupDetailDto(base.id(), base.reservationNo(), base.patientName(), base.gender(), base.birthDate(),
                base.phoneNo(), base.reservationDate(), base.examType(), base.statusCode(), base.statusName(),
                base.doctorName(), base.memo(), examItems);
    }

    public Map<String, Object> updateStatus(Long id, String statusCode) {
        System.out.println("=== [SERVICE] updateStatus START ===");
        System.out.println("id = " + id);
        System.out.println("statusCode = " + statusCode);

        try {
            int updated = jdbcTemplate.update(
                    "UPDATE HC_CHECKUP_RESERVATION SET STATUS_CODE = ?, UPDATED_AT = SYSTIMESTAMP WHERE CHECKUP_ID = ?",
                    statusCode, id
            );

            if (updated == 0) {
                throw new IllegalArgumentException("변경 대상이 없습니다. id=" + id);
            }

            return Map.of(
                    "id", id,
                    "statusCode", statusCode,
                    "statusName", statusName(statusCode),
                    "message", "상태가 정상적으로 변경되었습니다."
            );
        }
        catch (Exception e) {
            System.out.println("=== [SERVICE] updateStatus ERROR ===");
            System.out.println("id = " + id);
            System.out.println("statusCode = " + statusCode);
            e.printStackTrace();
            throw e;
        }
    }

    private RowMapper<CheckupSummaryDto> summaryMapper() {
        return (rs, rowNum) -> new CheckupSummaryDto(
                rs.getLong("CHECKUP_ID"),
                rs.getString("RESERVATION_NO"),
                rs.getString("PATIENT_NAME"),
                formatDate(rs.getDate("BIRTH_DATE") == null ? null : rs.getDate("BIRTH_DATE").toLocalDate()),
                rs.getString("PHONE_NO"),
                formatDateTime(rs.getTimestamp("RESERVATION_DT") == null ? null : rs.getTimestamp("RESERVATION_DT").toLocalDateTime()),
                rs.getString("EXAM_TYPE"),
                rs.getString("STATUS_CODE"),
                rs.getString("STATUS_NAME"),
                rs.getString("DOCTOR_NAME")
        );
    }

    private RowMapper<CheckupDetailDto> detailMapper() {
        return (rs, rowNum) -> new CheckupDetailDto(
                rs.getLong("CHECKUP_ID"),
                rs.getString("RESERVATION_NO"),
                rs.getString("PATIENT_NAME"),
                rs.getString("GENDER"),
                formatDate(rs.getDate("BIRTH_DATE") == null ? null : rs.getDate("BIRTH_DATE").toLocalDate()),
                rs.getString("PHONE_NO"),
                formatDateTime(rs.getTimestamp("RESERVATION_DT") == null ? null : rs.getTimestamp("RESERVATION_DT").toLocalDateTime()),
                rs.getString("EXAM_TYPE"),
                rs.getString("STATUS_CODE"),
                rs.getString("STATUS_NAME"),
                rs.getString("DOCTOR_NAME"),
                rs.getString("MEMO"),
                List.of()
        );
    }

    private String formatDate(LocalDate value) {
        return value == null ? "" : value.format(DATE_FMT);
    }

    private String formatDateTime(LocalDateTime value) {
        return value == null ? "" : value.format(DATETIME_FMT);
    }

    private String statusName(String code) {
        return switch (code) {
            case "WAIT" -> "접수대기";
            case "RECV" -> "접수완료";
            case "ING" -> "검사중";
            case "DONE" -> "완료";
            default -> code;
        };
    }
}
