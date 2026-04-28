FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

RUN dotnet tool install -g Microsoft.Web.LibraryManager.Cli
RUN ln -s ~/.dotnet/tools/libman /usr/local/bin/libman

WORKDIR /src
COPY ["src/demo.Web.Mvc/demo.Web.Mvc.csproj", "src/demo.Web.Mvc/"]
COPY ["src/demo.Web.Core/demo.Web.Core.csproj", "src/demo.Web.Core/"]
COPY ["src/demo.Application/demo.Application.csproj", "src/demo.Application/"]
COPY ["src/demo.Core/demo.Core.csproj", "src/demo.Core/"]
COPY ["src/demo.EntityFrameworkCore/demo.EntityFrameworkCore.csproj", "src/demo.EntityFrameworkCore/"]
WORKDIR "/src/src/demo.Web.Mvc"
RUN dotnet restore 

WORKDIR /src
COPY ["src/demo.Web.Mvc", "src/demo.Web.Mvc"]
COPY ["src/demo.Web.Core", "src/demo.Web.Core"]
COPY ["src/demo.Application", "src/demo.Application"]
COPY ["src/demo.Core", "src/demo.Core"]
COPY ["src/demo.EntityFrameworkCore", "src/demo.EntityFrameworkCore"]
WORKDIR "/src/src/demo.Web.Mvc"
RUN libman restore
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "demo.Web.Mvc.dll"]
