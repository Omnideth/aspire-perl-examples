#!/usr/bin/env bash
set -e

echo "Installing system dependencies..."
sudo apt-get update && \
    sudo apt-get install -y --no-install-recommends perl cpanminus libpq-dev build-essential socat bubblewrap && \
    sudo apt-get clean -y && \
    sudo rm -rf /var/lib/apt/lists/*

echo "Installing Aspire CLI..."
curl -sSL https://aspire.dev/install.sh | bash -s -- --version 17.0.0
export PATH="$HOME/.aspire/bin:$PATH"

dotnet --list-sdks
aspire --version
node --version

echo "Done!"
