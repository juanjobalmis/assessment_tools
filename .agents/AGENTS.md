# Directrices para Agentes de Inteligencia Artificial (AGENTS.md)

Este documento establece las reglas y directrices obligatorias que todos los agentes de IA deben seguir al trabajar en el repositorio **assessment_tools**.

---

## 1. Esquema de Parámetros y Estilo de Código
- **Firmas y Esquemas:** Respetar de forma estricta los esquemas de parámetros, tipos de datos, estructuras e interfaces existentes en el proyecto.
- **Estilo de Código:** Seguir las convenciones de código, nombrado y formateo configuradas en el proyecto (ej. `.editorconfig`), manteniendo la consistencia visual y sintáctica con el resto del código base.

## 2. Reutilización de Código Existente
- **Maximizar la Reutilización:** Reutilizar el código ya implementado en la medida de lo posible.
- **Auditoría Previa:** Antes de añadir nuevas funciones, clases o herramientas auxiliares, se debe inspeccionar el repositorio para aprovechar módulos, wrappers y utilidades ya desarrolladas.

## 3. Confirmación Previa para Modificaciones
- **Solicitud de Confirmación:** Si una tarea requiere modificar, refactorizar o alterar código que ya está implementado y funcional, **se debe solicitar confirmación previa al usuario** antes de aplicar los cambios.
- **Transparencia:** La solicitud debe explicar claramente qué archivos/métodos se planean modificar, la razón del cambio y el impacto esperado.

## 4. Testeo
- No se deben pasar los test existentes tras cualquier modificación. Si el egante quiere pasar los test, debe solicitar confirmación al usuario antes de ejecutar cualquier test.