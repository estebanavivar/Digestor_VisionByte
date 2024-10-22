@echo off
set API_URL=http://localhost/portavows/valorDispositivo?denominador=1
set API_POOL=DefaultAppPool

:CHECK_API
REM Realizar una solicitud HTTP a la API para verificar su estado
curl -s -o nul -w "%%{http_code}" %API_URL% > response.txt

REM Leer el código de estado de la respuesta
set /p statusCode=<response.txt

REM Verificar si la API no responde con código 200 (OK)
if "%statusCode%" neq "200" (
    echo La API no está respondiendo correctamente. Reiniciando...

    REM Reiniciar el pool de aplicaciones
    C:\Windows\System32\inetsrv\appcmd start apppool /apppool.name:%API_POOL%
) else (
    echo La API está activa.
)

REM Esperar antes de volver a verificar el estado
timeout /t 20 /nobreak > nul

REM Volver a verificar el estado de la API
goto CHECK_API
