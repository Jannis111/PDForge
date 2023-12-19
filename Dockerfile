# Use the official .NET Core SDK as a base image
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build-env

# Set the working directory
WORKDIR /app

# Copy the entire solution to the container
COPY . .

#RUN nuget.exe restore MessageProcessor.csproj -SolutionDirectory ../ -Verbosity normal
#RUN MSBuild.exe MessageProcessor.csproj /t:build /p:Configuration=Release /p:OutputPath=./out
RUN dotnet restore

# Build the solution
RUN dotnet publish -c Release -o out

RUN apt-get update && apt-get install -y libfontconfig1

# Run your unit tests
RUN dotnet test

# Build a runtime image
# FROM mcr.microsoft.com/dotnet/aspnet:7.0
# WORKDIR /App

# # # Copy the published output from the build image
# COPY --from=build-env /App/bin/Release/net7.0 .

# # # Set the entry point for your application
# ENTRYPOINT ["dotnet", "PDForgeAPI.dll"]