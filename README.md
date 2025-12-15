# Best Practices – UDLA Workshop  
Aplicativo MVC con Patrones de Diseño

## Descripción
Este proyecto corresponde al taller formativo de la materia Ingeniería Web, cuyo objetivo es analizar un sistema MVC existente y aplicar patrones de diseño para mejorar su arquitectura, mantenibilidad y escalabilidad.

La solución implementa un prototipo funcional para la gestión de vehículos, cumpliendo con las restricciones del proyecto y aplicando buenas prácticas de ingeniería de software.

---

## Problemas Identificados
- Acoplamiento entre el controlador y la persistencia de datos.
- Uso incorrecto del repositorio, generando inconsistencias en el estado.
- Dependencia implícita de base de datos inexistente.
- Creación rígida de vehículos, poco escalable.
- Ausencia de un mecanismo centralizado para valores por defecto.

---

## Patrones de Diseño Aplicados

### Factory Method
Se implementó para encapsular la creación de distintos modelos de vehículos (Mustang, Explorer, Escape), permitiendo agregar nuevos modelos sin modificar el controlador.

### Singleton
Se utilizó para el repositorio en memoria, garantizando una única fuente de datos mientras no existe una base de datos.

### Template Method
Se aplicó para definir el proceso estándar de creación de vehículos, agregando automáticamente:
- El año actual
- 20 propiedades por defecto

Esto permite minimizar cambios en futuros sprints.

---

## Funcionalidades Implementadas
- Agregar vehículos con un solo clic.
- Soporte para múltiples modelos.
- Aplicación automática de valores por defecto.
- Manejo del estado del vehículo (motor, combustible).
- Persistencia temporal en memoria.

---

## Restricciones Consideradas
- No existe base de datos.
- El sistema debe funcionar completamente en memoria.
- El diseño debe ser extensible y mantenible.

---

## Tecnologías
- ASP.NET Core MVC
- C#
- .NET
- Git / GitHub

---

## Ejecución del Proyecto
```bash
dotnet restore
dotnet build
dotnet run

La aplicación se ejecuta en:

http://localhost:5000

https://localhost:5001
