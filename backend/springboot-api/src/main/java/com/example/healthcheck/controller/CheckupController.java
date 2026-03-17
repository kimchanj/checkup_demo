package com.example.healthcheck.controller;

import com.example.healthcheck.dto.CheckupDetailDto;
import com.example.healthcheck.dto.CheckupSummaryDto;
import com.example.healthcheck.dto.StatusUpdateRequest;
import com.example.healthcheck.service.CheckupService;
import org.springframework.web.bind.annotation.*;

import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("/api/checkups")
@CrossOrigin(origins = "*")
public class CheckupController {
    private final CheckupService checkupService;

    public CheckupController(CheckupService checkupService) {
        this.checkupService = checkupService;
    }

    @GetMapping
    public List<CheckupSummaryDto> getCheckups(@RequestParam(required = false) String patientName,
                                               @RequestParam(required = false) String statusCode) {
        return checkupService.getCheckups(patientName, statusCode);
    }

    @GetMapping("/{id}")
    public CheckupDetailDto getCheckup(@PathVariable Long id) {
        return checkupService.getCheckup(id);
    }

    @PutMapping("/{id}/status")
    public Map<String, Object> updateStatus(@PathVariable Long id, @RequestBody StatusUpdateRequest request) {
        return checkupService.updateStatus(id, request.statusCode());
    }
}
