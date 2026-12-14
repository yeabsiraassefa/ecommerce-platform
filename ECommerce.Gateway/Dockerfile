# Start with the tools needed to compile C#
# From selects starting image and sdk:10.0 contains .net10 and its build tools
# AS build names this stage build, so we can refer it ot it alter
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# Choose  a working folder inside the build environment
WORKDIR /src

# Copy source code into it
# First . the build context main ECommerce folder and
# Second . : the cirrent folder inside Doker
COPY . . 

# Compile and prepare the gateway to run
RUN dotnet publish ECommerce.Gateway/ECommerce.Gateway.csproj \
    -c Release \
    -o /out \
    /p:UseAppHost=false

# Put the published app into the runtime image.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
# Set the working folder for the running application.
WORKDIR /app

# Copy the published files from the build stage's /out folder
# into the current folder in this stage, /app.
COPY --from=build /out .

# Configure ASP.NET Core to listen on port 8080.
ENV ASPNETCORE_HTTP_PORTS=8080

# Document the port the application uses.
# This does not publish the port to our Mac.
EXPOSE 8080

# Run this command when a container starts from the image:
# dotnet ECommerce.Gateway.dll
ENTRYPOINT ["dotnet", "ECommerce.Gateway.dll"]