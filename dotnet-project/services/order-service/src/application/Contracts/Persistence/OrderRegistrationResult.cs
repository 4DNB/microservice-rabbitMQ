using OrderService.Domain;

namespace OrderService.Application;

public record OrderRegistrationResult(bool Created, Order Order);
