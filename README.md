# Unidad 9 - Conectividad

## Descripción
Aplicación móvil desarrollada con .NET MAUI y C# que permite consultar información de usuarios mediante un servicio web, verificando la conexión a internet y manejando posibles errores de comunicación.

## Objetivo
Implementar conectividad, notificaciones y manejo de errores en una aplicación móvil, además de generar una versión APK para Android.

## Tecnologías utilizadas
- C#
- .NET MAUI
- XAML
- Visual Studio
- API REST (JSONPlaceholder)
- HttpClient
- CommunityToolkit.Maui

## Funcionalidades
- Verificación de conexión a internet.
- Detección de cambios en la conectividad.
- Consulta de usuarios desde un servicio web.
- Manejo de errores HTTP.
- Botón para reintentar solicitudes.
- Notificaciones mediante Toast o Snackbar.
- Generación de APK para Android.

## Servicio web
API utilizada:

https://jsonplaceholder.typicode.com/users

## Pruebas
1. **Con internet:** comprobar que se carguen correctamente los usuarios.
2. **Sin internet:** verificar el aviso de desconexión.
3. **Error del servidor:** comprobar el mensaje de error y el botón Reintentar.

## Distribución
La aplicación se prepara para su compilación en modo Release y generación de un APK instalable para Android.

<img width="345" height="800" alt="image" src="https://github.com/user-attachments/assets/ac530ee1-b716-4c40-90fc-96a2651a8832" />
<img width="351" height="800" alt="image" src="https://github.com/user-attachments/assets/c9eda1dc-5e70-4362-95a5-25577ffaf923" />



