package com.example.orders.exception;

import org.springframework.http.HttpStatus;

public class OrderConflictException extends OrderServiceException {
    public OrderConflictException(String message) {
        super(HttpStatus.CONFLICT, message);
    }
}
