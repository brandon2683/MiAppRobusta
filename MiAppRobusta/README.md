## Pruebas de funcionamiento

### Prueba 1 — Con internet
1. Wi-Fi/datos activos. `Connectivity.Current.NetworkAccess == Internet`.
2. Pulsar "Cargar datos".
3. Resultado esperado: se muestra el JSON y aparece el Toast
   "Operación completada correctamente". Sin banner de error.

### Prueba 2 — Sin internet
1. Activar modo avión o desactivar Wi-Fi/datos.
2. El banner "⚠ Sin conexión a internet" aparece automáticamente
   (evento `ConnectivityChanged`).
3. Pulsar "Cargar datos": se muestra alerta "Sin conexión" y
   el botón "Reintentar". Al reactivar la red, el banner desaparece.

### Prueba 3 — Error del servidor
1. Cambiar temporalmente `BaseAddress` a un endpoint que devuelva 500
   (p. ej. httpbin.org/status/500).
2. Pulsar "Cargar datos".
3. Resultado esperado: mensaje "El servidor respondió con un error
   (código 500)." + botón "Reintentar". Al corregir la URL y reintentar,
   se completa la operación y aparece el Toast.