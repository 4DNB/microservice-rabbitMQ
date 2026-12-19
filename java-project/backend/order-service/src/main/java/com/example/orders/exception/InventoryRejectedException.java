package com.example.orders.exception;

import org.springframework.http.HttpStatusCode;

public class InventoryRejectedException extends OrderServiceException {
    public InventoryRejectedException(HttpStatusCode statusCode, String message) {
        super(statusCode, message);
    }
}
