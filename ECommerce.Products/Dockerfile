# Build stage: the SDK contains the tools needed to compile C#.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy source from the build context: our main ECommerce folder.
COPY . .

# Compile Products and place its runnable files in /out.
RUN dotnet publish ECommerce.Products/ECommerce.Products.csproj \
    -c Release \
    -o /out \
    /p:UseAppHost=false

# Runtime stage: contains what ASP.NET Core needs to run.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Copy only the published application from the build stage.
COPY --from=build /out .

# Listen on port 8080 inside the container.
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

# Run Products when a container starts.
ENTRYPOINT ["dotnet", "ECommerce.Products.dll"]