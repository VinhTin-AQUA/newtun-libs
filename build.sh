#!/bin/bash

dotnet build -c Release

##################### build WebUISharp #####################

dotnet pack WebUISharp/WebUISharp.csproj -c Release -o ./packages --no-build 


##################### build #####################

