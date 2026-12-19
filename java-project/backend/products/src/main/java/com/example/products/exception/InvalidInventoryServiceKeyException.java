package com.example.products.exception;

import org.springframework.http.HttpStatus;

public class InvalidInventoryServiceKeyException extends ProductsServiceException {
    public InvalidInventoryServiceKeyException(String message) {
        super(HttpStatus.UNAUTHORIZED, message);
    }
}
