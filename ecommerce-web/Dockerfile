# Build stage: Node.js includes npm for installing dependencies.
FROM node:22-bookworm-slim AS build
WORKDIR /app

# Copy dependency definitions first.
COPY package.json package-lock.json ./

# Install the exact dependency versions recorded in the lockfile.
RUN npm ci

# Copy the web app source, excluding .dockerignore entries.
COPY . .

# Ensure the public folder exists, even if the app has no public files.
RUN mkdir -p public

# Build the app and generate the standalone server.
RUN npm run build

# Runtime stage: start with a fresh Node.js image.
FROM node:22-bookworm-slim AS runtime
WORKDIR /app

# Run Next.js in production mode.
ENV NODE_ENV=production

# Listen on port 3000 on all container network interfaces.
ENV PORT=3000
ENV HOSTNAME=0.0.0.0

# Copy the server and its required dependencies.
COPY --from=build /app/.next/standalone ./

# Copy generated browser assets such as JavaScript and CSS.
COPY --from=build /app/.next/static ./.next/static

# Copy public assets such as images.
COPY --from=build /app/public ./public

# Document the port used by the web server.
EXPOSE 3000

# Start the standalone server when the container starts.
CMD ["node", "server.js"]