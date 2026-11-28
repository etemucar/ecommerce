# 1. Projeyi derlemek için .NET SDK kullanılır
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 2. SADECE çözüm dosyasını ve proje dosyalarını kopyala
# Bu, tüm projeler arası bağımlılıkların çözülmesini sağlar.
COPY ["ECommerce.sln", "ECommerce.sln"]
COPY ["ECommerce.Api/*.csproj", "ECommerce.Api/"]
COPY ["ECommerce.Core/*.csproj", "ECommerce.Core/"]
COPY ["ECommerce.Service/*.csproj", "ECommerce.Service/"]

# 3. Bağımlılıkları yükle (Restore)
# Solution dosyasını restore etmek, tüm projelerin bağımlılıklarını çözer.
RUN dotnet restore "ECommerce.sln"

# 4. Kalan tüm uygulama dosyalarını kopyala
COPY . .

# 5. Çalışma dizinini API klasörüne taşı
WORKDIR /src

# 6. Uygulamayı derle (Geliştirme için bu satırı yorum satırı olarak bırakabilirsiniz)
# RUN dotnet publish "ECommerce.Api.csproj" -c Release -o /app/publish 

# YENİ EKLENECEK ADIM
# 7. Uygulamayı geliştirme modunda (watch ile) başlat.
# Proje dosyasının yolunu açıkça belirtmek, daha önceki hatayı çözer.
# Komutu direkt olarak API projesi dizininde çalıştırdığınız için sadece "run" da yetebilir
# ama yolu belirtmek her zaman daha güvenlidir.
CMD ["dotnet", "watch", "run", "--project", "ECommerce.Api.csproj"] 
# VEYA basitçe:
# CMD ["dotnet", "watch", "run"] 