package com.example.orders.exception;

import org.springframework.http.HttpStatus;

public class InventoryReservationMismatchException extends OrderServiceException {
    public InventoryReservationMismatchException(String message) {
        super(HttpStatus.BAD_GATEWAY, message);
    }
}
