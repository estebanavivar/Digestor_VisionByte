# Guía de programación

## Introducción
La solución está dividida en __3 proyectos__:

1. __Digestor Suplente y Colon__: el programa principal, donde se ejecuta la lógica del programa.
2. __PortavoWS__: el web service en el que se leen los PHMetros de Portavo.
3. __PortavoClient__: el cliente del web service.

A su vez, en el proyecto existe un archivo llamado *monitor.bat* que controla también que el servicio web se está ejecutando correctamente.

Esta estructura se propuso debido a que fallos en la dll proporcionada por el fabricante Portavo, el programa crasheaba. De esta forma, se aisla el crash en el servicio web, y en caso de que la dll creashee el programa, el programa principal sigue vivo, y puede reiniciar de nuevo mediante el IIS el web service.

## Instalación de aplicación y servicio web
### Instalar el IIS

El web service se ejecuta en el IIS de Windows. Mediante los siguientes pasos se puede instalar el IIS:

1. Abrir el Panel de Control y hacer clic en Desinstalar un programa
2. En menú de la izquierda clic en Activar o desactivar las características de Windows
3. Ir a la sección de Internet Information Services y dejar configurado el IIS con los siguiente activado:
I. Herramientas de administración web
II. Servicios World Wide Web
4. Clic en Aceptar y esperar a que se complete la instalación.

### Crear la aplicación

5. Abrir el explorador de archivos e Ir a la ruta “C:\inetpub\wwwroot\” 
6. Copiar aquí la carpeta “portavows”
7. Abrir IIS desde el buscador de Windows
8. Expandir hasta encontrar la carpeta “portavows”
9. Clic derecho sobre la carpeta y en el menú emergente elegir la opción “Convertir en aplicación”
10. En la ventana de “Agregar aplicación” dejar las opciones por defecto y hacer clic en Aceptar
11.	Para probar funcionamiento de la Api, abrir un navegador y colocar la siguiente ruta: http://localhost/portavows/api/valorDispositivo?denominador=2

En caso de error lo mas probable es que la PC no tenga instalado el .Net Framework 7.0
Descargar desde la siguiente ruta y luego instalar
https://dotnet.microsoft.com/es-es/download/dotnet/thank-you/sdk-7.0.408-windows-x64-installer

### Ejecución de la aplicación

Para ejecutar la aplicación, principal, es necesario ejecutarla en __modo administrador__, para que esta tenga permisos para reiniciar el IIS en caso de que fuera necesario.

Habrá que ejecutar el *monitor.bat* primero en modo administrador, y en segundo lugar, ejecutar el programa principal *Digestor Suplente y Colon*.

Es necesario contar con la aplicación de National Instruments NI MAX, dado que de otra manera el programa no arrancará.

El programa cuenta con modo simulación para desarrollo en local, sin las bombas y todo el hardware físico. Para ello, iremos al archivo `Control.cs` y modificar la línea `static bool Simulacion = false;` por `true`.

De esta manera, el programa iniciará en modo local y se podrá programar sin la necesidad del hardware.

Si el servicio web se ha levantado correctamente, y se han seguido todos los pasos, debería levantarse el programa.

__NOTA__: Si es la primera vez que se ejecuta la aplicación, es probable que los números de serie de los dispositivos portavos no estén bien configurados. Hará falta configurarlos mediante click en el dispositivo e introduciendo el número de serie que corresponda.

## Testeo con el prototipo cliente

Para comprobar las conexiones con el cliente de portavo, se pueden seguir los siguientes pasos:

1. Ejecutar el archivo “PortavoClient.exe”
2. En el campo Url colocar lo siguiente: http://localhost/portavows/api/valorDispositivo
3. Hacer clic en Iniciar para comenzar a hacer llamados a la API cada 1 segundo. 
4. Si necesita que el intervalo sea mayor primero Detener el proceso con el botón Detener, y aumentar el valor y luego clic en iniciar.
5.	Para forzar un error no controlado en el método de la API use el botón Forzar división por 0.