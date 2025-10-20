#!/bin/bash
dotnet publish -c Release -o out
dotnet out/CrudAppApi.dll
