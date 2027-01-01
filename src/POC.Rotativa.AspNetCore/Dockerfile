# The jammy package is the newest one for Ubuntu, and also works in the later version used by the .NET image.
FROM scratch AS wkhtmltopdf
ADD --checksum=sha256:4f723b2691ad8638a9df960e0421d346d7315083e3583a334f33362280ddba15 https://github.com/wkhtmltopdf/packaging/releases/download/0.12.6.1-3/wkhtmltox_0.12.6.1-3.jammy_amd64.deb /wkhtmltox.deb

# Without USER, because the debugger runs this stage and needs root to read the HTTPS certificate of a Linux host.
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
RUN --mount=type=bind,from=wkhtmltopdf,source=/wkhtmltox.deb,target=/tmp/wkhtmltox.deb \
    apt-get update \
    && apt-get install --yes --no-install-recommends fonts-liberation /tmp/wkhtmltox.deb \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY ["Directory.Build.props", "./"]
COPY ["src/POC.Rotativa.AspNetCore/POC.Rotativa.AspNetCore.csproj", "src/POC.Rotativa.AspNetCore/"]
RUN dotnet restore "src/POC.Rotativa.AspNetCore/POC.Rotativa.AspNetCore.csproj" -p:Configuration=Release
COPY . .
WORKDIR "/src/src/POC.Rotativa.AspNetCore"
RUN dotnet build "POC.Rotativa.AspNetCore.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "POC.Rotativa.AspNetCore.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
USER app
ENTRYPOINT ["dotnet", "POC.Rotativa.AspNetCore.dll"]
