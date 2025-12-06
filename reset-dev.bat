@echo off
REM Script para reset completo do ambiente Docker

echo ⚠️  ATENÇÃO: Este script irá remover TODOS os dados do ambiente de desenvolvimento!
echo.
set /p confirm=Tem certeza? (s/N):

if /i not "%confirm%"=="s" (
    echo Operação cancelada.
    pause
    exit /b 0
)

echo.
echo 🧹 Removendo ambiente completo...

REM Parar todos os containers
echo 📦 Parando containers...
docker-compose down

REM Remover volumes
echo 💾 Removendo volumes...
docker-compose down -v
docker volume prune -f

REM Remover imagens do projeto
echo 🖼️ Removendo imagens...
docker image rm solarenergy-app 2>nul

REM Limpar cache do Docker
echo 🗑️ Limpando cache...
docker system prune -f

echo.
echo ✅ Reset completo realizado!
echo 💡 Execute start-dev.bat para recriar o ambiente.
echo.
pause