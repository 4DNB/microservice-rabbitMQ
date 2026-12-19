package com.example.products.exception;

import org.springframework.http.HttpStatus;

public class InventoryServiceConfigurationException extends ProductsServiceException {
    public InventoryServiceConfigurationException(String message) {
        super(HttpStatus.SERVICE_UNAVAILABLE, message);
    }
}
