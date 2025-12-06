#!/bin/bash
# Script para inicialização completa do ambiente Docker

echo "🚀 Iniciando ambiente de desenvolvimento Solar Energy..."

# Verificar se Docker está rodando
if ! docker info > /dev/null 2>&1; then
    echo "❌ Docker não está rodando. Por favor, inicie o Docker Desktop."
    exit 1
fi

# Parar containers existentes se houver
echo "🛑 Parando containers existentes..."
docker-compose down

# Limpar volumes se solicitado
if [ "$1" = "--clean" ]; then
    echo "🧹 Limpando volumes existentes..."
    docker-compose down -v
    docker volume prune -f
fi

# Fazer build das imagens
echo "🔨 Building aplicação..."
docker-compose build

# Iniciar serviços
echo "🚀 Iniciando serviços..."
docker-compose up -d

# Aguardar SQL Server ficar pronto
echo "⏳ Aguardando SQL Server ficar disponível..."
timeout=60
counter=0
while ! docker-compose exec -T sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U SA -P 'SolarEnergy123!' -Q "SELECT 1" > /dev/null 2>&1; do
    sleep 2
    counter=$((counter + 2))
    if [ $counter -ge $timeout ]; then
        echo "❌ Timeout aguardando SQL Server"
        docker-compose logs sqlserver
        exit 1
    fi
done

echo "✅ SQL Server está pronto!"

# Executar migrations e seed
echo "🌱 Executando migrations e seed de dados..."
docker-compose exec solarenergy-app dotnet ef database update
docker-compose exec solarenergy-app dotnet run --args="seed"

echo ""
echo "🎉 Ambiente iniciado com sucesso!"
echo ""
echo "📱 Acesse a aplicação em: http://localhost:8080"
echo "🗄️ SQL Server em: localhost:1433 (SA/SolarEnergy123!)"
echo "🔑 Redis em: localhost:6379"
echo ""
echo "👥 Usuários de teste:"
echo "   Admin: admin@solarenergy.local / Admin123!"
echo "   Empresa: solarpro@empresa.local / Solar123!"
echo "   Cliente: joao.silva@cliente.local / Cliente123!"
echo ""
echo "📊 Para ver logs: docker-compose logs -f"
echo "🛑 Para parar: docker-compose down"