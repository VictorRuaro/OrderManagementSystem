# ADR-001: Arquitectura de microservicios

**Estado:** Aceptado

## Contexto

Order Management System requiere administrar productos, inventarios y pedidos. Cada capacidad de negocio posee reglas, responsabilidades y necesidades de evolución diferentes.

El proyecto también tiene como objetivo desarrollar competencias prácticas en arquitectura distribuida con .NET.

## Decisión

Implementar una arquitectura de microservicios utilizando ASP.NET Core y .NET 10.

Los servicios iniciales serán:

- Catalog Service.
- Ordering Service.
- Inventory Service.

Cada servicio controlará su propio modelo de dominio y persistencia. Internamente se utilizará Clean Architecture.

## Alternativas consideradas

- Arquitectura monolítica.
- Monolito modular.
- Arquitectura de microservicios.

## Consecuencias positivas

- Separación de responsabilidades de negocio.
- Posibilidad de despliegues independientes.
- Escalabilidad por servicio.
- Evolución autónoma de los componentes.

## Consecuencias negativas

- Mayor complejidad operativa.
- Necesidad de gestionar fallos de comunicación.
- Mayor dificultad para garantizar consistencia de datos.
- Necesidad de observabilidad y pruebas distribuidas.

## Justificación

Se seleccionan microservicios principalmente por los objetivos de aprendizaje del proyecto. Para un sistema pequeño de producción, un monolito modular podría representar una alternativa más económica y sencilla.