# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

ENV ConnectionString="Server=host.docker.internal,4444;Database=ICCC_VMD;User Id=sa;Password=puducherry@123;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
ENV IsMSSQL=true


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Ajeevi.IoT.Smart-Pole/Ajeevi.IoT.Smart-Pole.csproj", "Ajeevi.IoT.Smart-Pole/"]
RUN dotnet restore "./Ajeevi.IoT.Smart-Pole/Ajeevi.IoT.Smart-Pole.csproj"
COPY . .
WORKDIR "/src/Ajeevi.IoT.Smart-Pole"
RUN dotnet build "./Ajeevi.IoT.Smart-Pole.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Ajeevi.IoT.Smart-Pole.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Ajeevi.IoT.Smart-Pole.dll"]

# vmd-api

#docker build -t vmd-api .
#docker buildx build --platform linux/amd64 -t ajeevi32189/vmd-api:dev --push .


#ALTER TABLE tbl_User
#ADD CONSTRAINT UQ_tbl_User_UserName UNIQUE (UserName);
#
#delete from [ICCC_VMD].[dbo].[tbl_User] where Id = 63905800111592