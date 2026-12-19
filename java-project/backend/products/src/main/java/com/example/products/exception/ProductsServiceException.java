package com.example.products.exception;

import org.springframework.http.HttpStatusCode;

public abstract class ProductsServiceException extends RuntimeException {

    private final HttpStatusCode statusCode;

    protected ProductsServiceException(HttpStatusCode statusCode, String message) {
        super(message);
        this.statusCode = statusCode;
    }

    public HttpStatusCode getStatusCode() {
        return statusCode;
    }
}
