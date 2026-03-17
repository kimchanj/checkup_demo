package com.example.healthcheck.dto;

public record CheckupSummaryDto(
        Long id,
        String reservationNo,
        String patientName,
        String birthDate,
        String phoneNo,
        String reservationDate,
        String examType,
        String statusCode,
        String statusName,
        String doctorName
) {}
