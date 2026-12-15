# ADR-003: Consistencia y concurrencia en Inventory Service

**Estado:** Aceptado

## Contexto

Inventory Service administra existencias físicas, unidades reservadas y disponibilidad de productos.

Las solicitudes concurrentes pueden provocar sobreventa si consultan y modifican simultáneamente las mismas cantidades sin un mecanismo de control.

Las interrupciones de red también pueden provocar solicitudes duplicadas.

## Decisión

Implementar Inventory Service utilizando Clean Architecture, Entity Framework Core 10 y una base de datos SQL Server independiente denominada InventoryDb.

StockItem será el Aggregate Root responsable de proteger las cantidades de inventario y coordinar las transiciones de Reservation.

Se utilizará concurrencia optimista mediante RowVersion en StockItem y Reservation.

Las modificaciones de inventario y reservas se persistirán dentro de una misma transacción local.

La creación de reservas será idempotente mediante ReservationId generado por el consumidor.

## Invariantes

- Las existencias físicas no pueden ser negativas.
- Las existencias reservadas no pueden ser negativas.
- Las existencias reservadas no pueden superar las físicas.
- Una reserva confirmada o liberada no puede regresar al estado Pending.
- Una solicitud repetida con el mismo identificador no puede duplicar la reserva.

## Alternativas consideradas

- Bloqueos pesimistas.
- Actualizaciones SQL atómicas.
- Transacciones con aislamiento Serializable.
- Procesamiento serializado mediante mensajería.

## Consecuencias positivas

- Prevención de sobreventa.
- Consistencia transaccional local.
- Independencia de Catalog Service.
- Protección frente a solicitudes duplicadas.
- Compatibilidad con múltiples réplicas del microservicio.

## Consecuencias negativas

- Posibles conflictos bajo alta contención.
- Necesidad de gestionar reintentos de forma controlada.
- Complejidad adicional para pedidos con múltiples productos.
- Necesidad futura de auditoría, expiración de reservas y coordinación distribuida.

## Trabajo pendiente

- Registro idempotente de movimientos de inventario.
- Expiración automática de reservas.
- Integración con Catalog y Ordering.
- Autenticación y autorización.
- Transactional Outbox y eventos de integración.
- Pruebas de carga y optimización para productos de alta demanda.