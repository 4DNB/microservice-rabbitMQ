package com.example.products.exception;

import org.springframework.http.HttpStatus;

public class InventoryConflictException extends ProductsServiceException {
    public InventoryConflictException(String message) {
        super(HttpStatus.CONFLICT, message);
    }
}
