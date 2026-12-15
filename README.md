# E-commerce platform

A Next.js web app signs users in through Auth0. An ASP.NET Core gateway routes requests to two services backed by PostgreSQL. Products manages the catalogue and categories. Orders calls Products to look up catalogue items when handling orders.

## How a request travels

1. The user signs in with Google and receives an access token for the gateway.
2. The [gateway controller](ECommerce.Gateway/Controllers/GatewayController.cs) routes requests under `/api/products`, `/api/categories` and `/api/orders`.
3. The gateway obtains a machine-to-machine (M2M) token for the destination API. Orders uses its own M2M credentials when calling Products.

The user token and service tokens have different audiences. The [Auth0 actions](auth0/) pass the user's name and email through the service calls.

## Configure Auth0

Register three RS256 APIs with these identifiers:
- https://ecommerce-gateway
- https://ecommerce-products
- https://ecommerce-orders

Create a regular web application with Google login:
- Callback URL: http://localhost:3000/api/auth/callback
- Allowed logout URL: http://localhost:3000
- Allowed web origin: http://localhost:3000
- Audience: https://ecommerce-gateway

Create and authorize these M2M applications:
- Gateway M2M: Products and Orders APIs.
- Orders M2M: Products API.

For Products and Orders, use per-application client access authorization.
These internal APIs do not require user-delegated access.

Deploy `auth0/post-login.js` as a Post Login Action and attach it to
the Post Login flow. Deploy `auth0/credentials-exchange.js` as a
Credentials Exchange Action and attach it to the Machine to Machine
flow. Apply both flow changes.

The login token contains `name` and `email_address`. Internal tokens use `https://ecommerce/claims/name` and `email_address`.

## Run locally

Use Docker Desktop with Compose and an internet connection. From the repository root, create the local configuration files.

```bash
cp .env.example .env
cp ecommerce-web/.env.local.example ecommerce-web/.env.local
openssl rand -hex 32
```

Set the gateway and order service credentials in `.env`. Put the generated value in `AUTH0_SECRET` in `ecommerce-web/.env.local` and complete the remaining web application settings. If you use another tenant, update the Auth0 domains in `docker-compose.yml` and the API `appsettings.json` files. Keep both local environment files out of Git.

```bash
docker compose up -d --build
docker compose ps
```

| Component | Local address |
| --- | --- |
| Web app | http://localhost:3000 |
| Gateway | http://localhost:5100/api |
| Products | http://localhost:5101 |
| Orders | http://localhost:5102 |
| PostgreSQL | `localhost:5433` |

Both database contexts apply migrations at startup. A new catalogue is empty. Create a category before adding a product.

## Check the gateway

Sign in at http://localhost:3000 and copy the gateway access token. In Bash, run the following and paste the token at the prompt.

```bash
read -rs -p "Gateway access token: " TOKEN
echo
curl -i http://localhost:5100/api/products -H "Authorization: Bearer $TOKEN"
unset TOKEN
```

Repeat the request without the authorization header to check that the gateway rejects it. Use `docker compose logs` to inspect service calls.

## Stop the stack

`docker compose down` stops the containers and preserves the `postgres_data` volume. Adding `-v` deletes the database volume.
