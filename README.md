# Sistema Integral de Información (SII) - Módulo de Asignación de Tutores (ASP.NET Core MVC)

Este proyecto contiene la solución lista para abrirse y ejecutarse directamente en **Visual Studio 2022** (.NET 8).

## Características Implementadas
1. **Arquitectura MVC Limpia:** Organización estándar en `Models`, `Controllers` y `Views`.
2. **Prioridad a Primer Semestre:** Alertas y resaltado automático para estudiantes de nuevo ingreso sin tutor.
3. **Tope Estricto de 40 Tutorados:** Validación en backend y frontend para bloquear la asignación si el profesor alcanza los 40 alumnos.
4. **Semáforo Socioeconómico:** Detección de estudio socioeconómico pendiente y condiciones de vulnerabilidad con distintivos visuales.
5. **Listo para Ejecutar:** Viene preconfigurado con una base de datos en memoria (`UseInMemoryDatabase`) y datos de prueba (`DbInitializer`) para que inicie inmediatamente sin requerir configuración previa de SQL Server.

## Cómo Abrirlo en Visual Studio
1. Descomprime el archivo `.zip`.
2. Haz doble clic en el archivo de solución `SII.Tutorias.sln`.
3. Presiona **F5** (o el botón verde de reproducción *SII.Tutorias.Web* o *https*).
4. El navegador se abrirá automáticamente en la pantalla de **Asignación de Tutores**.