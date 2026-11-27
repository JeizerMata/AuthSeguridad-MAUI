# AuthSeguridad

Aplicación .NET MAUI que implementa autenticación contra una API REST con almacenamiento seguro de tokens.

## Funcionalidades

- **Login** con POST a `https://dummyjson.com/auth/login`
- **Almacenamiento seguro** del token con `SecureStorage` y nombre con `Preferences`
- **Perfil protegido** con GET a `/auth/me` usando `Authorization: Bearer`
- **Sesión automática**: si existe token guardado, va directo al perfil
- **Cerrar sesión**: elimina token con `SecureStorage.Remove`
- **Manejo de errores**: credenciales incorrectas (400) y fallos de conexión

## Credenciales de prueba

- Usuario: `emilys`
- Contraseña: `emilyspass`

## Estructura

```
Models/         → LoginRequest, LoginResponse, UserProfile
Services/       → AuthService (POST login, GET perfil con Bearer)
ViewModels/     → LoginViewModel, PerfilViewModel
Views/          → LoginPage (IsPassword), PerfilPage (imagen, datos)
Converters/     → IsNotNullConverter
```

## Capturas

### Login
_(captura del formulario de login)_

### Perfil
_(captura del perfil con imagen, nombre y correo)_

### Error de credenciales
_(captura del mensaje de error)_

## Tecnologías

- .NET MAUI (.NET 10)
- CommunityToolkit.Mvvm
- System.Text.Json
- SecureStorage / Preferences
- HttpClient con Bearer Token
