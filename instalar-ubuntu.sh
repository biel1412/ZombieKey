#!/usr/bin/env bash
# Instala o Unity Hub no Ubuntu (repositorio oficial da Unity).
set -euo pipefail

if [ "$(dpkg --print-architecture)" != "amd64" ]; then
  echo "O Unity Hub para Linux so funciona em computadores amd64 (x86_64)."
  exit 1
fi

if ! command -v unityhub >/dev/null; then
  sudo apt-get update
  sudo apt-get install -y curl gpg
  sudo install -d /etc/apt/keyrings
  curl -fsSL https://hub.unity3d.com/linux/keys/public | sudo gpg --dearmor --yes -o /etc/apt/keyrings/unityhub.gpg
  echo "deb [arch=amd64 signed-by=/etc/apt/keyrings/unityhub.gpg] https://hub.unity3d.com/linux/repos/deb stable main" \
    | sudo tee /etc/apt/sources.list.d/unityhub.list >/dev/null
  sudo apt-get update
  sudo apt-get install -y unityhub
fi

echo
echo "Unity Hub instalado. Agora, dentro dele:"
echo "  1. Entre na sua conta e instale uma versao LTS em Installs."
echo "  2. Em Projects > Add > Add project from disk, escolha:"
echo "     $(cd "$(dirname "$0")" && pwd)"
echo "  3. Abra o projeto e aperte Play."
