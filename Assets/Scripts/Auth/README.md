# Auth Client — Unity Authentication Library

---

## Table of Contents

- [Installation](#installation)
- [Dependencies](#dependencies)
- [Quick Start](#quick-start)
- [Providers](#providers)
- [Configuration](#configuration)
- [Link / Unlink](#link--unlink)
- [Logout](#logout)
- [User Data](#user-data)
- [Session Persistence](#session-persistence)
- [API Reference](#api-reference)
- [Backend Endpoints](#backend-endpoints)

---

## Installation

**Window → Package Manager → + → Add package from git URL:**

```
https://github.com/Suvorovm/UnityAuthClient.git?path=Assets/Scripts/Auth
```

Or add manually to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.suvorov.auth": "https://github.com/Suvorovm/UnityAuthClient.git?path=Assets/Scripts/Auth#0.0.1"
  }
}
```

---

## Dependencies

| Package | Version | Source |
|---|---|---|
| `com.cysharp.unitask` | 2.3.2 | Git |
| `com.suvorov.common` (CGK) | 0.0.60 | Git |
| `com.cgk.webkit` | 0.0.1 | Git |
| `com.unity.nuget.newtonsoft-json` | 3.2.2 | Registry |

**Optional SDKs** (enabled via Scripting Define Symbols):

| Define | SDK | Provider |
|---|---|---|
| `AUTH_GOOGLE` | Google Sign-In | `GoogleAuthProvider` |
| `AUTH_FACEBOOK` | Facebook SDK | `FacebookAuthProvider` |
| `AUTH_GOOGLE_PLAY` | Google Play Games | `GooglePlayAuthProvider` |

Configure defines via the **Auth → Provider Settings** editor window.

---

## Quick Start

Minimal setup with the Device provider:

```csharp
using Auth.Descriptor;
using Auth.Encryption;
using Auth.Model.Results;
using Auth.Service;
using Auth.Service.Provider;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WebKit.Controller;
using WebKit.Model;

public class AuthBootstrap : MonoBehaviour
{
    [SerializeField] private string _apiBaseUrl = "https://api.example.com/";

    private IAuthService _authService;

    private async void Start()
    {
        // 1. Load XML config
        AuthDescriptor descriptor = AuthConfigLoader.Load("Config/Auth");

        // 2. Create HTTP client (WebKit)
        IRequestSender requestSender = new RequestSender(new RequestSenderConfig(_apiBaseUrl));

        // 3. Create token encryptor
        var encryptor = new AesTokenEncryptor(new DeviceKeyProvider());
        var userInfoService = new UserInfoService(encryptor);

        // 4. Create providers
        var deviceProvider = new DeviceAuthProvider(
            requestSender,
            descriptor.GetParamsFor(ProviderType.Device)
        );

        // 5. Create AuthService
        _authService = new AuthService(
            new IAuthProvider[] { deviceProvider },
            userInfoService,
            requestSender
        );

        await _authService.Init();

        // 6. Authenticate
        AuthResult result = await _authService.Authenticate(ProviderType.Device);

        if (result.IsSuccess)
            Debug.Log($"Logged in: {result.User.Login}, new user: {result.IsNewUser}");
        else
            Debug.LogError($"Error: {result.Error}");
    }
}
```

---

## Providers

### Device (always available)

Identifies the user by a unique device hash (SHA-256 + salt from config). No SDK required.

```csharp
AuthResult result = await _authService.Authenticate(ProviderType.Device);
```

### Google OAuth (`AUTH_GOOGLE`)

Requires Google Sign-In SDK. Opens an OAuth WebView via WebKit.

```csharp
#if AUTH_GOOGLE
var googleProvider = new GoogleAuthProvider(requestSender, descriptor.GetParamsFor(ProviderType.Google));

_authService = new AuthService(
    new IAuthProvider[] { deviceProvider, googleProvider },
    userInfoService,
    requestSender
);

AuthResult result = await _authService.Authenticate(ProviderType.Google);
#endif
```

### Facebook (`AUTH_FACEBOOK`)

Requires Facebook SDK (`.dll` in `Assets/FacebookSDK/`).

```csharp
#if AUTH_FACEBOOK
var facebookProvider = new FacebookAuthProvider(requestSender);

AuthResult result = await _authService.Authenticate(ProviderType.Facebook);
#endif
```

### Google Play Games (`AUTH_GOOGLE_PLAY`)

Android only. Requires `com.google.play.games` in `manifest.json`.

```csharp
#if AUTH_GOOGLE_PLAY
var googlePlayProvider = new GooglePlayAuthProvider(requestSender);

AuthResult result = await _authService.Authenticate(ProviderType.GooglePlay);
#endif
```

---

## Configuration

The XML config file must be placed at `Resources/Config/Auth.xml`.

```xml
<auth>
  <provider providerType="device">
    <param key="authSalt" value="your_secret_salt_here" />
  </provider>

  <provider providerType="google">
    <param key="clientId" value="YOUR_GOOGLE_CLIENT_ID.apps.googleusercontent.com" />
    <param key="redirectUri" value="com.yourcompany.yourgame:/oauth2callback" />
  </provider>
</auth>
```

Valid `providerType` values: `device`, `google`, `apple`, `facebook`, `emailPassword`.

---

## Link / Unlink

```csharp
// Link a Google account to the current user
LinkErrorCodes linkResult = await _authService.LinkAccount(ProviderType.Google);

if (linkResult == LinkErrorCodes.None)
    Debug.Log("Google linked successfully");
else
    Debug.LogError($"Link error: {linkResult}");

// Unlink
UnLinkResultCodes unlinkResult = await _authService.UnLinkAccount(ProviderType.Google);
```

---

## Logout

```csharp
LogoutResult result = await _authService.Logout();

// LogoutResult.Success  — logged out successfully
// LogoutResult.NoLogged — user was not logged in
// LogoutResult.UnHandle — network error (session already cleared locally)
```

---

## User Data

```csharp
if (_authService.HasUser())
{
    UserModel user = _authService.GetUser();

    Debug.Log(user.UserId);       // long
    Debug.Log(user.Login);        // string
    Debug.Log(user.Role);         // string
    Debug.Log(user.AccessToken);  // JWT string

    foreach (ProviderType pt in user.ProviderTypes)
        Debug.Log($"Provider: {pt}");
}
```

---

## Session Persistence

`UserInfoService` implements `ISnapshotService` from CGK. The refresh token is AES-encrypted and persisted via the CGK Snapshot system, so the session survives app restarts automatically.

---

## API Reference

### `IAuthService`

| Method | Returns | Description |
|---|---|---|
| `Init()` | `UniTask` | Initializes all providers |
| `Authenticate(providerType, params?)` | `UniTask<AuthResult>` | Login or register |
| `Logout()` | `UniTask<LogoutResult>` | Logout |
| `LinkAccount(providerType)` | `UniTask<LinkErrorCodes>` | Link a provider to current user |
| `UnLinkAccount(providerType)` | `UniTask<UnLinkResultCodes>` | Unlink a provider |
| `GetUser()` | `UserModel` | Returns current user |
| `HasUser()` | `bool` | Whether an active session exists |

### `AuthResult`

| Property | Type | Description |
|---|---|---|
| `IsSuccess` | `bool` | `true` if no errors |
| `User` | `UserModel?` | User data |
| `IsNewUser` | `bool` | `true` on first login |
| `Error` | `AuthErrorCode` | Error code |

### `AuthErrorCode`

| Value | Description |
|---|---|
| `None` | Success |
| `ValidationError` | Validation error |
| `InnerTokenValidation` | Invalid token |
| `AccountAlreadyRegistered` | Account already exists |
| `UnhandledError` | Unhandled error |

---

## Backend Endpoints

| Route | Method | Purpose |
|---|---|---|
| `auth/register` | POST | Register new user |
| `auth/login` | POST | Login |
| `auth/refresh` | POST | Refresh token rotation |
| `auth/link` | POST | Link provider |
| `auth/unLink` | POST | Unlink provider |
| `auth/logout` | PATCH | Logout |

---
---

# Auth Client — Unity Authentication Library (RU)

---

## Содержание

- [Установка](#установка)
- [Зависимости](#зависимости)
- [Быстрый старт](#быстрый-старт)
- [Провайдеры](#провайдеры)
- [Конфигурация](#конфигурация)
- [Привязка / отвязка](#привязка--отвязка)
- [Выход](#выход)
- [Данные пользователя](#данные-пользователя)
- [Сохранение сессии](#сохранение-сессии)
- [Справочник по API](#справочник-по-api)
- [Backend-эндпоинты](#backend-эндпоинты)

---

## Установка

**Window → Package Manager → + → Add package from git URL:**

```
https://github.com/Suvorovm/UnityAuthClient.git?path=Assets/Scripts/Auth
```

Или добавьте вручную в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.suvorov.auth": "https://github.com/Suvorovm/UnityAuthClient.git?path=Assets/Scripts/Auth#0.0.1"
  }
}
```

---

## Зависимости

| Пакет | Версия | Источник |
|---|---|---|
| `com.cysharp.unitask` | 2.3.2 | Git |
| `com.suvorov.common` (CGK) | 0.0.60 | Git |
| `com.cgk.webkit` | 0.0.1 | Git |
| `com.unity.nuget.newtonsoft-json` | 3.2.2 | Registry |

**Опциональные SDK** (подключаются через Scripting Define Symbols):

| Дефайн | SDK | Провайдер |
|---|---|---|
| `AUTH_GOOGLE` | Google Sign-In | `GoogleAuthProvider` |
| `AUTH_FACEBOOK` | Facebook SDK | `FacebookAuthProvider` |
| `AUTH_GOOGLE_PLAY` | Google Play Games | `GooglePlayAuthProvider` |

Настройка дефайнов: **Auth → Provider Settings** в меню редактора.

---

## Быстрый старт

Минимальная настройка с Device-провайдером:

```csharp
using Auth.Descriptor;
using Auth.Encryption;
using Auth.Model.Results;
using Auth.Service;
using Auth.Service.Provider;
using Cysharp.Threading.Tasks;
using UnityEngine;
using WebKit.Controller;
using WebKit.Model;

public class AuthBootstrap : MonoBehaviour
{
    [SerializeField] private string _apiBaseUrl = "https://api.example.com/";

    private IAuthService _authService;

    private async void Start()
    {
        // 1. Загружаем XML-конфиг
        AuthDescriptor descriptor = AuthConfigLoader.Load("Config/Auth");

        // 2. Создаём HTTP-клиент (WebKit)
        IRequestSender requestSender = new RequestSender(new RequestSenderConfig(_apiBaseUrl));

        // 3. Создаём шифровщик токена
        var encryptor = new AesTokenEncryptor(new DeviceKeyProvider());
        var userInfoService = new UserInfoService(encryptor);

        // 4. Создаём провайдеры
        var deviceProvider = new DeviceAuthProvider(
            requestSender,
            descriptor.GetParamsFor(ProviderType.Device)
        );

        // 5. Создаём AuthService
        _authService = new AuthService(
            new IAuthProvider[] { deviceProvider },
            userInfoService,
            requestSender
        );

        await _authService.Init();

        // 6. Аутентификация
        AuthResult result = await _authService.Authenticate(ProviderType.Device);

        if (result.IsSuccess)
            Debug.Log($"Вошёл: {result.User.Login}, новый пользователь: {result.IsNewUser}");
        else
            Debug.LogError($"Ошибка: {result.Error}");
    }
}
```

---

## Провайдеры

### Device (всегда доступен)

Идентифицирует пользователя по уникальному хешу устройства (SHA-256 + соль из конфига). SDK не требуется.

```csharp
AuthResult result = await _authService.Authenticate(ProviderType.Device);
```

### Google OAuth (`AUTH_GOOGLE`)

Требует Google Sign-In SDK. Открывает OAuth WebView через WebKit.

```csharp
#if AUTH_GOOGLE
var googleProvider = new GoogleAuthProvider(requestSender, descriptor.GetParamsFor(ProviderType.Google));

_authService = new AuthService(
    new IAuthProvider[] { deviceProvider, googleProvider },
    userInfoService,
    requestSender
);

AuthResult result = await _authService.Authenticate(ProviderType.Google);
#endif
```

### Facebook (`AUTH_FACEBOOK`)

Требует Facebook SDK (`.dll` в `Assets/FacebookSDK/`).

```csharp
#if AUTH_FACEBOOK
var facebookProvider = new FacebookAuthProvider(requestSender);

AuthResult result = await _authService.Authenticate(ProviderType.Facebook);
#endif
```

### Google Play Games (`AUTH_GOOGLE_PLAY`)

Только Android. Требует `com.google.play.games` в `manifest.json`.

```csharp
#if AUTH_GOOGLE_PLAY
var googlePlayProvider = new GooglePlayAuthProvider(requestSender);

AuthResult result = await _authService.Authenticate(ProviderType.GooglePlay);
#endif
```

---

## Конфигурация

Файл конфигурации должен находиться по пути `Resources/Config/Auth.xml`.

```xml
<auth>
  <provider providerType="device">
    <param key="authSalt" value="ваша_секретная_соль" />
  </provider>

  <provider providerType="google">
    <param key="clientId" value="ВАШ_GOOGLE_CLIENT_ID.apps.googleusercontent.com" />
    <param key="redirectUri" value="com.yourcompany.yourgame:/oauth2callback" />
  </provider>
</auth>
```

Допустимые значения `providerType`: `device`, `google`, `apple`, `facebook`, `emailPassword`.

---

## Привязка / отвязка

```csharp
// Привязать Google-аккаунт к текущему пользователю
LinkErrorCodes linkResult = await _authService.LinkAccount(ProviderType.Google);

if (linkResult == LinkErrorCodes.None)
    Debug.Log("Google успешно привязан");
else
    Debug.LogError($"Ошибка привязки: {linkResult}");

// Отвязать
UnLinkResultCodes unlinkResult = await _authService.UnLinkAccount(ProviderType.Google);
```

---

## Выход

```csharp
LogoutResult result = await _authService.Logout();

// LogoutResult.Success  — выход выполнен успешно
// LogoutResult.NoLogged — пользователь не был авторизован
// LogoutResult.UnHandle — сетевая ошибка (сессия уже очищена локально)
```

---

## Данные пользователя

```csharp
if (_authService.HasUser())
{
    UserModel user = _authService.GetUser();

    Debug.Log(user.UserId);       // long
    Debug.Log(user.Login);        // string
    Debug.Log(user.Role);         // string
    Debug.Log(user.AccessToken);  // JWT-строка

    foreach (ProviderType pt in user.ProviderTypes)
        Debug.Log($"Провайдер: {pt}");
}
```

---

## Сохранение сессии

`UserInfoService` реализует `ISnapshotService` из CGK. Refresh-токен шифруется AES и сохраняется через систему CGK Snapshot — сессия автоматически переживает перезапуск приложения.

---

## Справочник по API

### `IAuthService`

| Метод | Возвращает | Описание |
|---|---|---|
| `Init()` | `UniTask` | Инициализирует все провайдеры |
| `Authenticate(providerType, params?)` | `UniTask<AuthResult>` | Вход или регистрация |
| `Logout()` | `UniTask<LogoutResult>` | Выход из аккаунта |
| `LinkAccount(providerType)` | `UniTask<LinkErrorCodes>` | Привязать провайдер к текущему пользователю |
| `UnLinkAccount(providerType)` | `UniTask<UnLinkResultCodes>` | Отвязать провайдер |
| `GetUser()` | `UserModel` | Возвращает текущего пользователя |
| `HasUser()` | `bool` | Есть ли активная сессия |

### `AuthResult`

| Свойство | Тип | Описание |
|---|---|---|
| `IsSuccess` | `bool` | `true` если нет ошибок |
| `User` | `UserModel?` | Данные пользователя |
| `IsNewUser` | `bool` | `true` при первом входе |
| `Error` | `AuthErrorCode` | Код ошибки |

### `AuthErrorCode`

| Значение | Описание |
|---|---|
| `None` | Успех |
| `ValidationError` | Ошибка валидации |
| `InnerTokenValidation` | Невалидный токен |
| `AccountAlreadyRegistered` | Аккаунт уже существует |
| `UnhandledError` | Необработанная ошибка |

---

## Backend-эндпоинты

| Маршрут | Метод | Назначение |
|---|---|---|
| `auth/register` | POST | Регистрация нового пользователя |
| `auth/login` | POST | Вход |
| `auth/refresh` | POST | Ротация refresh-токена |
| `auth/link` | POST | Привязка провайдера |
| `auth/unLink` | POST | Отвязка провайдера |
| `auth/logout` | PATCH | Выход |
