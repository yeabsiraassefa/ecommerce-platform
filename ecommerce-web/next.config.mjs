/** @type {import('next').NextConfig} */
const nextConfig = {
  // Generate a standalone server for our Docker image.
  output: "standalone",
};

export default nextConfig;