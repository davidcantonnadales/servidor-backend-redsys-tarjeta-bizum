# Redsys Bizum Demo (.NET)

Ejemplo real de integración por redirección con Redsys para:

- pago con tarjeta
- pago con Bizum (`DS_MERCHANT_PAYMETHODS = z`)

Stack:

- ASP.NET Core MVC (`net9.0`)
- firma `HMAC_SHA512_V2`
- verificación de notificación online y de URLs `OK/KO`

## Estructura

```text
solucion/
├── RedsysBizumDemo.sln
├── RedsysBizumDemo.Web/
│   ├── Controllers/
│   ├── Services/
│   ├── Models/
│   └── Views/
└── RedsysBizumDemo.Tests/
```

## Credenciales sandbox (Redsys)

Configuradas en `RedsysBizumDemo.Web/appsettings.json`:

- `MerchantCode`: `999008881`
- `Terminal`: `001`
- `SignatureKey`: `sq7HjrUOBfKmC576ILgskD5srU870gJ7`
- Gateway test: `https://sis-t.redsys.es:25443/sis/realizarPago`

## Requisito crítico para callbacks

`Redsys:NotificationBaseUrl` debe ser una URL pública y accesible por Redsys:

- dominio real, o
- túnel tipo `ngrok`

Si usas `localhost`, Redsys no podrá enviar la notificación online.

## Ejecutar

```bash
dotnet restore
dotnet build -c Release
dotnet run --project RedsysBizumDemo.Web/RedsysBizumDemo.Web.csproj
```

Abrir:

- `https://localhost:7206` (perfil https)

## Flujo implementado

1. Formulario en `/` con importe, pedido y descripción.
2. Botón tarjeta o Bizum.
3. Backend firma `Ds_MerchantParameters` y responde vista auto-submit.
4. Navegador redirige a Redsys.
5. Redsys envía:
   - notificación server-to-server a `/payments/notification`
   - redirección del usuario a `/payments/result/ok` o `/payments/result/ko`
6. El backend verifica firma en ambos casos.

## Test de no regresión de firma

Los tests validan el vector oficial de Redsys:

```bash
dotnet test -c Release
```

Archivo:

- `RedsysBizumDemo.Tests/UnitTest1.cs`

## Referencias oficiales

- Firmar una operación (HMAC SHA-512):  
  https://pagosonline.redsys.es/desarrolladores-inicio/documentacion-operativa/firmar-una-operacion/
- Crear una operación (redirección):  
  https://pagosonline.redsys.es/desarrolladores-inicio/documentacion-operativa/realizar-un-pago/
- Bizum en Redsys:  
  https://pagosonline.redsys.es/desarrolladores-inicio/documentacion-funcionalidades-avanzadas/operativa-bizum/
