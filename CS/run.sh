#!/bin/bash
set -e

cd "$(dirname "$0")"

dotnet run -- \
  ../outputs/catalogo_de_salida_C.json \
  ../outputs/catalogo_de_salida_racket.json \
  ../outputs/catalogo_de_salida_prolog.json
