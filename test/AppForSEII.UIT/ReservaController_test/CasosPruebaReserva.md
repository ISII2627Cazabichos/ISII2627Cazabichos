# Pruebas funcionales: reserva de impresoras 3D

## Preparación

Ejecutar API y Web con la base de datos de desarrollo. La API siembra un cliente y tres impresoras de prueba en `Development`. Las credenciales de prueba predeterminadas se pueden reemplazar con `APPFORSEII_TEST_EMAIL` y `APPFORSEII_TEST_PASSWORD`.

Ejecutar desde la raíz:

```powershell
dotnet test test\AppForSEII.UIT\AppForSEII.UIT.csproj
```

## Casos automatizados

| Caso | Flujo cubierto | Resultado esperado |
|---|---|---|
| Filtrar impresoras sin coincidencias | Select, filtro por nombre | No se muestran tarjetas y aparece aviso sin resultados. |
| Añadir, cambiar duración y quitar | Select, carrito y duración | Continuar se habilita con impresoras y se deshabilita al quitar la última. |
| Datos obligatorios y modificación | Create, dato obligatorio y volver a Select | Se valida dirección vacía y se conserva la selección al modificarla. |
| Crear y consultar detalles | Create y Details | Se confirma la reserva y se muestran sus datos y total. |
| Reserva inexistente | Details, identificador no válido | Se muestra aviso de reserva no encontrada. |
