package com.example.orders.order.presentation;

import com.example.orders.inventory.InventoryClientException;
import com.example.orders.exception.OrderServiceException;
import jakarta.servlet.http.HttpServletRequest;
import jakarta.validation.ConstraintViolationException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.dao.DataIntegrityViolationException;
import org.springframework.http.HttpStatus;
import org.springframework.http.HttpStatusCode;
import org.springframework.http.ResponseEntity;
import org.springframework.http.converter.HttpMessageNotReadableException;
import org.springframework.web.bind.MethodArgumentNotValidException;
import org.springframework.web.bind.MissingRequestHeaderException;
import org.springframework.web.bind.MissingServletRequestParameterException;
import org.springframework.web.bind.annotation.ExceptionHandler;
import org.springframework.web.bind.annotation.RestControllerAdvice;
import org.springframework.web.method.annotation.MethodArgumentTypeMismatchException;
import org.springframework.web.server.ResponseStatusException;

import java.util.List;

@RestControllerAdvice
public class GlobalExceptionHandler {

    private static final Logger logger = LoggerFactory.getLogger(GlobalExceptionHandler.class);

    @ExceptionHandler(OrderServiceException.class)
    public ResponseEntity<ApiErrorResponse> handleOrderException(
            OrderServiceException exception,
            HttpServletRequest request
    ) {
        HttpStatusCode status = exception.getStatusCode();
        HttpStatus resolved = HttpStatus.resolve(status.value());
        String title = resolved == null ? "Error de pedido" : resolved.getReasonPhrase();
        return ResponseEntity.status(status).body(ApiErrorResponse.of(
                status.value(), title, exception.getMessage(), request.getRequestURI(), List.of()));
    }

    @ExceptionHandler(MethodArgumentNotValidException.class)
    public ResponseEntity<ApiErrorResponse> handleValidation(
            MethodArgumentNotValidException exception,
            HttpServletRequest request
    ) {
        List<String> details = exception.getBindingResult().getFieldErrors().stream()
                .map(error -> error.getDefaultMessage() == null ? "Valor no válido" : error.getDefaultMessage())
                .toList();
        return response(HttpStatus.BAD_REQUEST, "Error de validación",
                "La validación de los datos falló", request, details);
    }

    @ExceptionHandler(ConstraintViolationException.class)
    public ResponseEntity<ApiErrorResponse> handleConstraintViolation(
            ConstraintViolationException exception,
            HttpServletRequest request
    ) {
        List<String> details = exception.getConstraintViolations().stream()
                .map(violation -> violation.getMessage())
                .toList();
        return response(HttpStatus.BAD_REQUEST, "Error de validación",
                "La validación de los datos falló", request, details);
    }

    @ExceptionHandler({
            HttpMessageNotReadableException.class,
            MissingRequestHeaderException.class,
            MissingServletRequestParameterException.class,
            MethodArgumentTypeMismatchException.class,
            IllegalArgumentException.class
    })
    public ResponseEntity<ApiErrorResponse> handleBadRequest(Exception exception, HttpServletRequest request) {
        return response(HttpStatus.BAD_REQUEST, "Solicitud incorrecta",
                "La solicitud no tiene un formato válido", request, List.of());
    }

    @ExceptionHandler(DataIntegrityViolationException.class)
    public ResponseEntity<ApiErrorResponse> handleConflict(
            DataIntegrityViolationException exception,
            HttpServletRequest request
    ) {
        return response(HttpStatus.CONFLICT, "Conflicto",
                "La operación entra en conflicto con los datos existentes", request, List.of());
    }

    @ExceptionHandler(ResponseStatusException.class)
    public ResponseEntity<ApiErrorResponse> handleStatus(
            ResponseStatusException exception,
            HttpServletRequest request
    ) {
        HttpStatusCode status = exception.getStatusCode();
        HttpStatus resolved = HttpStatus.resolve(status.value());
        String title = resolved == null ? "Error de solicitud" : resolved.getReasonPhrase();
        String message = exception.getReason() == null ? title : exception.getReason();
        return ResponseEntity.status(status).body(ApiErrorResponse.of(
                status.value(), title, message, request.getRequestURI(), List.of()));
    }

    @ExceptionHandler(InventoryClientException.class)
    public ResponseEntity<ApiErrorResponse> handleInventoryFailure(
            InventoryClientException exception,
            HttpServletRequest request
    ) {
        HttpStatusCode status = exception.getStatusCode();
        int statusCode = status.is5xxServerError()
                ? status.value()
                : HttpStatus.BAD_GATEWAY.value();
        HttpStatus resolved = HttpStatus.resolve(statusCode);
        String title = resolved == null ? "Error de servicio dependiente" : resolved.getReasonPhrase();
        return ResponseEntity.status(statusCode).body(ApiErrorResponse.of(
                statusCode,
                title,
                "No se pudo completar la reserva de inventario",
                request.getRequestURI(),
                List.of()
        ));
    }

    @ExceptionHandler(Exception.class)
    public ResponseEntity<ApiErrorResponse> handleUnexpected(Exception exception, HttpServletRequest request) {
        logger.error("Unhandled exception processing {}", request.getRequestURI(), exception);
        return response(HttpStatus.INTERNAL_SERVER_ERROR, "Error interno del servidor",
                "Ocurrió un error inesperado", request, List.of());
    }

    private ResponseEntity<ApiErrorResponse> response(
            HttpStatus status,
            String title,
            String message,
            HttpServletRequest request,
            List<String> details
    ) {
        return ResponseEntity.status(status).body(ApiErrorResponse.of(
                status.value(), title, message, request.getRequestURI(), details));
    }
}
