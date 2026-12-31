FROM ubuntu:24.04

ENV DEBIAN_FRONTEND=noninteractive \
    DOTNET_ROOT=/opt/dotnet \
    PATH="/opt/dotnet:/root/.dotnet/tools:${PATH}"

RUN apt-get update -qq && apt-get install -y --no-install-recommends \
    ca-certificates curl git unzip python3 nodejs npm \
    libatomic1 libicu-dev zlib1g-dev \
    && rm -rf /var/lib/apt/lists/*

# .NET 10 SDK + wasm-tools workload (Emscripten 3.1.56)
RUN curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh \
    && bash /tmp/dotnet-install.sh --channel 10.0 --install-dir /opt/dotnet \
    && rm -f /tmp/dotnet-install.sh \
    && dotnet workload install wasm-tools --skip-manifest-update

WORKDIR /workspace/port
COPY . /workspace/port

RUN chmod +x scripts/*.sh scripts/*.py scripts/*.mjs 2>/dev/null || true \
    && ./scripts/fetch-sources.sh \
    && python3 ./scripts/apply-patches.py \
    && ./scripts/build-native.sh \
    && ./scripts/build-wasm.sh

EXPOSE 8765
CMD ["python3", "scripts/serve-dist.py", "--dir", "dist/wwwroot", "--port", "8765"]
