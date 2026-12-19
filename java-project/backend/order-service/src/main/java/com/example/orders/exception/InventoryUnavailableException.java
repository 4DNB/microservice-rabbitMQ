package com.example.orders.exception;

import org.springframework.http.HttpStatus;

public class InventoryUnavailableException extends OrderServiceException {
    public InventoryUnavailableException(String message) {
        super(HttpStatus.SERVICE_UNAVAILABLE, message);
    }
}
