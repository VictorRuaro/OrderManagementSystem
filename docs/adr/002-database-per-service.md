# ADR-002: Database per Service

**Estado:** Aceptado

## Contexto

Order Management System está compuesto por microservicios que necesitan evolucionar y desplegarse de manera independiente.

Catalog Service administra productos, categorías y precios. Ordering e Inventory administrarán sus propios datos y reglas de negocio.

## Decisión

Implementar el patrón Database per Service utilizando SQL Server y Entity Framework Core 10.

Cada microservicio será propietario de su base de datos, DbContext, configuraciones y migraciones.

Durante el desarrollo local se utilizará una instancia compartida de SQL Server con bases de datos lógicamente independientes.

## Restricciones

- No se permitirá el acceso directo a tablas pertenecientes a otros microservicios.
- No se crearán relaciones de clave foránea entre bases de datos de diferentes servicios.
- Los datos se compartirán mediante APIs REST y eventos de integración.
- Los permisos de base de datos deberán limitarse a los recursos de cada servicio.
- Las migraciones deberán versionarse y aplicarse mediante procesos controlados.

## Alternativas consideradas

- Una base de datos compartida por todos los microservicios.
- Tablas privadas dentro de una base de datos común.
- Servidores de base de datos independientes por microservicio.

## Consecuencias positivas

- Mayor autonomía de los servicios.
- Menor acoplamiento entre esquemas.
- Migraciones independientes.
- Posibilidad de escalar y cambiar la persistencia de cada servicio.

## Consecuencias negativas

- Mayor complejidad de consultas distribuidas.
- Necesidad de gestionar consistencia eventual.
- Posible duplicación controlada de información.
- Mayor esfuerzo operativo.

## Justificación

La autonomía de los microservicios es prioritaria para el proyecto. El aislamiento lógico inicial proporciona un equilibrio entre costos, simplicidad de desarrollo y separación de responsabilidades.