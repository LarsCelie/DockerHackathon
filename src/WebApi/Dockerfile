FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build-env  
  
# Add the Private NuGet source.  
## Install the Credential Provider to configure access to the Private NuGet source.  
RUN wget -qO- https://aka.ms/install-artifacts-credprovider.sh | bash  
  
# Copy files.  
WORKDIR /app  
COPY . ./  
  
# Restore and build project.  
WORKDIR /app/Application  
RUN --mount=type=secret,id=artifacts_token \
ARTIFACTS_ACCESS_TOKEN="$(cat /run/secrets/artifacts_token)" && \
export VSS_NUGET_EXTERNAL_FEED_ENDPOINTS="{ \
    \"endpointCredentials\":[{ \
      \"endpoint\":\"https://pkgs.dev.azure.com/company/_packaging/feedname/nuget/v3/index.json\", \
      \"password\":\"${ARTIFACTS_ACCESS_TOKEN}\"}]}" \
&& dotnet restore \
&& dotnet publish -c Release --no-restore -o out
  
# Build runtime image.  
FROM mcr.microsoft.com/dotnet/aspnet:10.0
USER $APP_UID
WORKDIR /app
COPY --from=build-env /app/Application/out .
ENTRYPOINT ["dotnet", "WebApi.dll"]