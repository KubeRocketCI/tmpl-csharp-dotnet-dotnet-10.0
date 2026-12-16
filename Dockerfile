FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine3.24
ENV ASPNETCORE_URLS=http://+:8080
WORKDIR /app
COPY /app ./
USER 1654
ENTRYPOINT ["dotnet", "aspnetapp.dll"]
