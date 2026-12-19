package com.example.products.exception;

import org.springframework.http.HttpStatus;

public class InvalidInventoryReservationException extends ProductsServiceException {
    public InvalidInventoryReservationException(String message) {
        super(HttpStatus.BAD_REQUEST, message);
    }
}
