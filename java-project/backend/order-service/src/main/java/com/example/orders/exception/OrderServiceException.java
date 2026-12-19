package com.example.orders.exception;

import org.springframework.http.HttpStatusCode;

public abstract class OrderServiceException extends RuntimeException {

    private final HttpStatusCode statusCode;

    protected OrderServiceException(HttpStatusCode statusCode, String message) {
        super(message);
        this.statusCode = statusCode;
    }

    public HttpStatusCode getStatusCode() {
        return statusCode;
    }
}
