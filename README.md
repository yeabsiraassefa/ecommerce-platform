# E-Commerce Docker

## Run
Requires Docker Desktop, internet access and Auth0 configuration.

1. Copy `.env.example` to `.env` and fill in the M2M credentials.
2. Copy `ecommerce-web/.env.local.example` to
   `ecommerce-web/.env.local` and fill in the web application's values.
3. Generate AUTH0_SECRET using `openssl rand -hex 32`.
4. Run `docker compose up -d --build`.
5. Open http://localhost:3000 and sign in with Google.
6. Copy the access token and use it as a Bearer token when calling
   Gateway at http://localhost:5100/api.

Actual Auth0 credentials are intentionally excluded from this submission.
The current tenant is configured in Compose and API appsettings files.
If using another tenant, update Auth0 domain settings there as well.

## Auth0 setup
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

Deploy auth0/post-login.js as a Post Login Action and attach it to
the Post Login flow. Deploy auth0/credentials-exchange.js as a
Credentials Exchange Action and attach it to the Machine to Machine
flow. Apply both flow changes.

The login token contains name and email_address. Internal M2M tokens
carry the name as https://ecommerce/claims/name and email as
email_address. The token services support the namespaced name claim.

## Services
- Web: localhost:3000
- Gateway: localhost:5100
- Products: localhost:5101
- Orders: localhost:5102
- PostgreSQL: localhost:5433

Containers communicate over the Compose network using service names.
PostgreSQL data persists in the postgres_data volume.
Both database contexts apply their existing migrations at startup.
A fresh database starts empty; create a category before a product.

## Verification
All required product, category and order routes were tested through
Gateway. Token rejection, M2M calls, name/email forwarding, Google login,
and startup against a fresh PostgreSQL volume were also tested.

## Stop and inspect
- docker compose ps
- docker compose logs
- docker compose down

Do not add -v to down unless you intend to delete the database volume.
