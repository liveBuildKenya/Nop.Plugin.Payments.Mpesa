# Pulse account-link exchange contract

Mpesa generates a cryptographically random 32-byte code when the payment information component is rendered. The code is unpadded base64url (43 characters). Mpesa stores only its SHA-256 hash, together with short-lived customer/store context, in the nopCommerce database. It expires after ten minutes.

The browser opens the configured Pulse `/account-link` URL with only these query parameters:

```text
storeKey={configured Pulse store key}&code={one-time code}
```

The code is a bearer capability. The Pulse account-link page should set `Referrer-Policy: no-referrer`, POST `storeKey` and `code` as JSON to `/bff/account-link/exchange` with its antiforgery token, then remove the code from the visible URL. Configure Pulse ingress and app logging to omit query strings on this route.

## Pulse to Mpesa exchange

Pulse resolves the ecommerce endpoint from server-side store configuration. It must not accept an endpoint URL from the browser. Its BFF sends this server-to-server request:

```http
POST https://{store-origin}/mpesa/passkey/exchange
Authorization: Bearer {PulsePasskeyClientSecret}
X-Client-Id: {PulsePasskeyClientId}
Content-Type: application/json
```

```json
{
  "code": "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA"
}
```

The all-`A` code is illustrative only. Production codes must be generated cryptographically at random.

Mpesa verifies the client ID and bearer secret, then atomically deletes the matching unexpired code row from its database. Only the request that deletes the row receives a response; retries and concurrent replays fail. The response is:

```json
{
  "handoff": "base64url-encoded-utf8-json",
  "signature": "base64url-hmac-sha256"
}
```

`signature` is HMAC-SHA256 over the exact ASCII `handoff` value using the store's `PulsePasskeySigningSecret`. The decoded JSON uses camelCase and contains `issuer`, `audience`, `purpose`, `customerId`, `customerGuid`, `email`, `username`, `firstName`, `lastName`, `storeId`, `storeUrl`, `returnUrl`, `nonce`, `issuedAt`, and `expiresAt`.

Pulse verifies the HMAC in constant time, validates audience, issuer, purpose, store ID, timestamps, and same-origin store and return URLs. Handoff lifetime is ten minutes. Pulse should persist the nonce with a unique database constraint before treating context as resolved. Email and names are hints; they do not authenticate a person or link accounts by themselves.

## Mpesa settings

Configure these in the Mpesa plugin:

- `PulsePasskeyUrl`: HTTPS URL for the Pulse `/account-link` page.
- `PulsePasskeyStoreKey`: the same key as the Pulse store entry; sent only browser-to-Pulse.
- `PulsePasskeyClientId` and `PulsePasskeyClientSecret`: credentials Pulse uses for the server-to-server exchange. Mpesa encrypts the client secret at rest.
- `PulsePasskeySigningSecret`: the same per-store signing secret configured in Pulse. Mpesa encrypts it at rest.

Use `https://{store-origin}/mpesa/passkey/exchange` for the Pulse store's fixed `ExchangeEndpoint`. `ClientSecret` and `SigningSecret` must each be at least 32 bytes and kept in server-side secret storage on Pulse.

This exchange resolves account-link context only. It does not complete a passkey assertion or attestation, create or refresh a Pulse JWT, confirm an account link, or authorize an Mpesa payment.
