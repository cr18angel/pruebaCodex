# API de autenticación con .NET (JWT)

Esta API implementa un flujo básico de autenticación con:

- **Registro** (`POST /auth/register`)
- **Login** (`POST /auth/login`)
- **Endpoint protegido** (`GET /auth/me`)

> Nota: el almacenamiento de usuarios es **en memoria** (solo para demo/desarrollo).

## Requisitos

- .NET 8 SDK

## Ejecutar

```bash
dotnet restore
dotnet run
```

Swagger quedará en:

- `https://localhost:xxxx/swagger`
- `http://localhost:xxxx/swagger`

## Endpoints

### 1) Registro

`POST /auth/register`

Body:

```json
{
  "email": "usuario@correo.com",
  "password": "secreto123"
}
```

### 2) Login

`POST /auth/login`

Body:

```json
{
  "email": "usuario@correo.com",
  "password": "secreto123"
}
```

Respuesta:

```json
{
  "accessToken": "<jwt>",
  "tokenType": "Bearer"
}
```

### 3) Ruta protegida

`GET /auth/me`

Header:

```http
Authorization: Bearer <jwt>
```

## Configuración JWT

En `appsettings.json` cambia especialmente:

- `Jwt:Key`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:ExpirationMinutes`

Usa una llave larga y segura en producción.
