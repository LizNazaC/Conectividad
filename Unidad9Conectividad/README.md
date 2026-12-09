# Unidad9Conectividad

Aplicación móvil .NET MAUI para consultar usuarios de JSONPlaceholder y practicar conectividad, consumo HTTP, notificaciones y distribución Android.

## Objetivo

Consultar y presentar nombre, correo electrónico, teléfono y ciudad de usuarios obtenidos desde `https://jsonplaceholder.typicode.com/users`. La aplicación muestra el estado de conectividad, permite actualizar o reintentar la consulta y traduce los fallos a mensajes en español.

## Tecnologías

- C# y XAML sobre .NET 10 MAUI.
- Android como plataforma principal.
- Patrón MVVM con `INotifyPropertyChanged`, `ObservableCollection` y comandos.
- `HttpClient` y `System.Text.Json`.
- `Connectivity.Current.NetworkAccess` y `Connectivity.Current.ConnectivityChanged`.
- .NET MAUI Community Toolkit 12.3.0 para notificaciones Toast.

## Paquetes NuGet

- `CommunityToolkit.Maui` 12.3.0.
- `Microsoft.Maui.Controls` (versión MAUI del SDK instalado).
- `Microsoft.Extensions.Logging.Debug` 10.0.0.

## Estructura

```text
Unidad9Conectividad/
├── Models/Usuario.cs
├── Services/ConnectivityService.cs
├── Services/UsuarioService.cs
├── ViewModels/UsuariosViewModel.cs
├── Views/UsuariosPage.xaml
├── Views/UsuariosPage.xaml.cs
├── Resources/AppIcon/
├── Platforms/Android/AndroidManifest.xml
├── App.xaml
├── AppShell.xaml
├── MauiProgram.cs
└── README.md
```

## Conectividad y consultas

`ConnectivityService` centraliza una sola suscripción al evento de conectividad de MAUI. La pantalla observa sus cambios y actualiza el banner en el hilo principal. El banner rojo muestra **«Sin conexión a internet»** mientras `NetworkAccess` no sea `Internet`; cuando vuelve la conexión, se oculta y se notifica la recuperación.

`UsuarioService` comprueba `Connectivity.Current.NetworkAccess` antes de iniciar cada solicitud. Si no hay acceso, cancela la consulta mediante una excepción de dominio que el ViewModel convierte en un mensaje comprensible. La consulta utiliza `HttpClient`, valida `IsSuccessStatusCode` y deserializa la respuesta JSON a objetos `Usuario`.

## Errores y reintentos

- Sin conectividad: se muestra un aviso y se ofrece **Reintentar**.
- `HttpRequestException`: se informa que no fue posible comunicarse con el servidor.
- `TaskCanceledException`: se informa que el servidor tardó demasiado.
- HTTP 400, 401, 403, 404 y 500: se presenta un mensaje en español específico para cada estado.
- Otros estados y errores inesperados: se muestra un mensaje general, sin exponer detalles técnicos.
- Un `SemaphoreSlim` impide solicitudes simultáneas. Mientras carga, se muestra el indicador y los comandos quedan deshabilitados.

## Notificaciones

El Toolkit se inicializa mediante `UseMauiCommunityToolkit()` en `MauiProgram.cs`. Se usan Toasts breves en español al finalizar la carga, actualizar, recuperar conexión o comunicar errores relevantes.

## Pruebas y depuración

Se verificó desde este entorno que `https://jsonplaceholder.typicode.com/users` respondió HTTP 200 con 10 usuarios y los campos requeridos en el primer registro. Esto prueba el endpoint, no la interacción de la aplicación. Las pruebas en pantalla y los breakpoints siguen pendientes porque no había un dispositivo/emulador Android conectado.

1. **Con internet — parcial**
   - Endpoint consultado directamente: HTTP 200, 10 usuarios y nombre/correo/teléfono/ciudad presentes.
   - Pendiente: abrir la aplicación, comprobar las tarjetas y el Toast de éxito, y colocar breakpoints en `UsuarioService.ObtenerUsuariosAsync` y en la carga del ViewModel.
2. **Sin internet — pendiente**
   - Desactivar Wi-Fi/datos con la aplicación abierta.
   - Confirmar el banner rojo y que Actualizar informa de la desconexión sin cerrar la aplicación.
   - Recuperar la red y comprobar que el banner se oculta y aparece la notificación.
3. **Error del servidor — pendiente**
   - Usar temporalmente una URL no disponible o una respuesta HTTP de error en entorno de prueba.
   - Confirmar el mensaje localizado, el botón Reintentar y que vuelve a iniciarse la solicitud.

## Ejecutar

Requisitos: Visual Studio con carga de trabajo **Desarrollo de interfaz de usuario de aplicaciones multiplataforma .NET (MAUI)**, .NET 10 y SDK/emulador Android.

```powershell
dotnet restore Unidad9Conectividad.csproj
dotnet build Unidad9Conectividad.csproj -f net10.0-android
dotnet build Unidad9Conectividad.csproj -t:Run -f net10.0-android
```

El permiso `INTERNET` y el estado de red están declarados en `Platforms/Android/AndroidManifest.xml`. La identidad de paquete es `com.unidad9.conectividad`; la versión visible es `1.0.0` y el código de versión es `1`.

## Release Android

La publicación Release se generó correctamente con:

```powershell
dotnet publish Unidad9Conectividad.csproj -f net10.0-android -c Release -p:AndroidPackageFormats=apk
```

- APK firmado generado: `bin/Release/net10.0-android/publish/com.unidad9.conectividad-Signed.apk`.
- Tamaño: 29 862 100 bytes.
- SHA-256: `C29B7CDD6D9192603C5B171AC0D1F9F8692BF6C7F8B60885220BFB7C83BA8C61`.
- Se verificó que el APK es un contenedor válido con `AndroidManifest.xml` y `classes.dex`. **No se instaló ni abrió en un dispositivo**: `adb` no está disponible en este entorno. Para una publicación de tienda, configurar firma propia mediante secretos/variables seguros; no distribuir una clave de depuración.

## Publicación en GitHub

No se ha publicado el artefacto desde este entorno. Para hacerlo manualmente: en el repositorio, abrir **Releases → Draft a new release**, crear/seleccionar la etiqueta `v1.0.0`, añadir notas y adjuntar el archivo `com.unidad9.conectividad-Signed.apk` indicado arriba. Para distribución pública, generar primero un APK firmado con una clave de publicación protegida y no guardarla en el repositorio.
