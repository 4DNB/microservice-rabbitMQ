package com.example.products.exception;

import org.springframework.http.HttpStatus;

public class ProductNotFoundException extends ProductsServiceException {
    public ProductNotFoundException(String message) {
        super(HttpStatus.NOT_FOUND, message);
    }
}
