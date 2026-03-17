package com.example.healthcheck.dto;

import java.util.List;

public record CheckupDetailDto(
        Long id,
        String reservationNo,
        String patientName,
        String gender,
        String birthDate,
        String phoneNo,
        String reservationDate,
        String examType,
        String statusCode,
        String statusName,
        String doctorName,
        String memo,
        List<String> examItems
) {}
