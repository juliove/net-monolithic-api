#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["services/authentication/Authentication.Api/Authentication.Api.csproj", "services/authentication/Authentication.Api/"]
COPY ["services/authentication/Authentication.Domain/Authentication.Domain.csproj", "services/authentication/Authentication.Domain/"]
COPY ["services/authentication/Authentication.Infrastructure/Authentication.Infrastructure.csproj", "services/authentication/Authentication.Infrastructure/"]
COPY ["services/authentication/Authentication.Application/Authentication.Application.csproj", "services/authentication/Authentication.Application/"]
COPY ["core/Core.Domain/Core.Domain.csproj", "core/Core.Domain/"]
COPY ["core/Core.Infrastructure/Core.Infrastructure.csproj", "core/Core.Infrastructure/"]
COPY ["core/Core.Application/Core.Application.csproj", "core/Core.Application/"]
RUN dotnet restore "services/authentication/Authentication.Api/Authentication.Api.csproj"
COPY . .
WORKDIR "/src/services/authentication/Authentication.Api"
RUN dotnet build "Authentication.Api.csproj" -c Release -o /app
RUN dotnet publish "Authentication.Api.csproj" -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
EXPOSE 80
ENTRYPOINT ["dotnet", "Authentication.Api.dll"]
