# Cambios implementados para integración del servidor PH TCP

## Resumen de cambios

Se ha migrado el sistema de lectura de PH desde el webservice a un cliente TCP que se conecta directamente al servidor PH implementado en C++ (`ph_server`).

## Archivos modificados

### 1. Nuevo cliente TCP: `PHServerClient.cs`
- **Ubicación**: `Digestor Suplente y Colon\Hardware\PHClient\PHServerClient.cs`
- **Función**: Cliente TCP que se conecta al servidor PH en C++ (puerto 8088)
- **Funcionalidades**:
  - Conexión automática con reintentos (máximo 5 intentos fallidos)
  - Lectura de todos los sensores con comando `read_all`
  - Parseo de respuesta JSON del servidor
  - Gestión de errores y reconexión automática

### 2. Clase `PortavoDevice` modificada
- **Ubicación**: `Digestor Suplente y Colon\Hardware\Pumps\Portavo.cs`
- **Cambios**:
  - Eliminadas todas las referencias al webservice
  - Los valores de PH y temperatura se actualizan directamente desde el cliente TCP
  - Métodos `Conectar()` y `Desconectar()` simplificados (ya no hacen conexiones individuales)
  - Agregada propiedad `SerialNumber` para compatibilidad
  - Agregada propiedad `Temperature` en float para compatibilidad

### 3. Clase `Control` modificada
- **Ubicación**: `Digestor Suplente y Colon\Logic\Control.cs`
- **Cambios principales**:
  - Eliminadas todas las referencias a IIS y webservice
  - Agregado cliente TCP (`cliente_ph`) como variable estática
  - Nuevo método `PH_reader_Tick()` que lee datos del servidor PH
  - Nuevo método `update_portavo_devices_values()` que actualiza los valores de PH en los dispositivos
  - Integración del cliente TCP en el timer principal `OnTimedEvent()`
  - Simplificado el método `InitializePHMeters()` (ya no inicializa IIS)
  - Agregado cierre del cliente TCP en `CloseApp()`

## Archivos eliminados

- `IISManager.cs` - Ya no necesario al eliminar dependencia del webservice
- `RestHelper.cs` - Ya no necesario al eliminar dependencia del webservice

## Protocolo de comunicación TCP

### Comando para leer todos los sensores:
```
Envío: "read_all"
```

### Respuesta del servidor (JSON):
```json
{
  "message": "OK",
  "SERIAL1": {
    "temp": 25.67,
    "ph": 7.45
  },
  "SERIAL2": {
    "temp": 26.12,
    "ph": 6.89
  }
}
```

### Gestión de errores:
- Si no hay sensores: `{"message": "empty"}`
- Si hay error: `{"message": "error", "error": "descripción del error"}`

## Configuración del servidor PH

1. **Compilar el servidor PH**: Usar el proyecto en `ph_server/`
2. **Ejecutar el servidor**: El servidor escucha en `127.0.0.1:8088`
3. **Verificar que la DLL Portavo**: esté en el mismo directorio que el ejecutable del servidor

## Instrucciones de uso

### Para ejecutar el sistema:

1. **Ejecutar el servidor PH** (proyecto C++):
   ```bash
   cd ph_server
   # Compilar y ejecutar el ph_server.exe
   ```

2. **Ejecutar la aplicación principal**:
   - Ya NO es necesario ejecutar `monitor.bat`
   - Ya NO es necesario configurar IIS
   - Ejecutar directamente `Digestor Suplente y Colon.exe`

### Configuración de números de serie

Los números de serie de los dispositivos PH se configuran igual que antes:
- Hacer clic en la etiqueta del PH correspondiente
- Introducir el número de serie del dispositivo
- El cliente TCP se encargará de obtener los datos del dispositivo correcto

## Beneficios de la migración

1. **Eliminación de dependencias**:
   - Ya no requiere IIS
   - Ya no requiere webservice
   - Ya no requiere `monitor.bat`

2. **Mayor estabilidad**:
   - Comunicación TCP directa más estable
   - Menos puntos de falla
   - Reconexión automática

3. **Simplificación del despliegue**:
   - Un solo ejecutable adicional (servidor PH)
   - No requiere configuración de IIS
   - Instalación más simple

4. **Mejor rendimiento**:
   - Comunicación directa TCP sin overhead HTTP
   - Menor latencia
   - Menos uso de recursos del sistema

## Compatibilidad

El código mantiene **100% compatibilidad** con la interfaz existente:
- Todas las propiedades de `PortavoDevice` funcionan igual
- Todos los métodos de `Control` funcionan igual
- La interfaz gráfica no requiere cambios
- Los controladores PH funcionan igual

## Notas importantes

- El servidor PH debe estar ejecutándose antes de iniciar la aplicación principal
- Si el servidor PH no está disponible, la aplicación funcionará pero los valores de PH serán -1
- El cliente TCP reintenta automáticamente la conexión cada segundo
- Después de 5 intentos fallidos, deja de intentar conectar hasta el siguiente ciclo del timer