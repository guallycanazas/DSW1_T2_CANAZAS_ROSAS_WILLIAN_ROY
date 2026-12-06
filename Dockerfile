FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.csproj ./
RUN dotnet restore DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.csproj

COPY . ./
RUN dotnet publish DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.csproj \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "DSW1_T2_CANAZAS_ROSAS_WILLIAN_ROY.dll"]
