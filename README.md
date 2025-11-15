# Personel Giriş-Çıkış Takip Sistemi

Bu proje, personel bilgilerini yönetmek için geliştirilmiş bir Windows masaüstü uygulamasıdır. WPF (Windows Presentation Foundation) teknolojisi kullanılarak C# ile geliştirilmiştir.

## Özellikler

- **Personel Listeleme**: Tüm personel bilgilerini DataGrid üzerinde görüntüleme
- **Personel Ekleme**: Yeni personel kaydı ekleme
- **Personel Silme**: Seçili personel kaydını silme
- **MySQL Veritabanı Entegrasyonu**: Personel bilgileri MySQL veritabanında saklanır

## Teknolojiler

- **.NET Framework 4.5.2**
- **WPF (Windows Presentation Foundation)**
- **MySQL Database** (MySql.Data.dll)
- **C#**

## Veritabanı Yapısı

Uygulama, MySQL veritabanında `personel` adında bir veritabanı ve `personeltakip` adında bir tablo kullanır.

### personeltakip Tablosu

| Sütun Adı | Veri Tipi | Açıklama |
|-----------|-----------|----------|
| id | INT | Birincil anahtar (otomatik artan) |
| personel_adi | VARCHAR | Personelin adı |
| personel_soyadi | VARCHAR | Personelin soyadı |
| baslangic_tarihi | VARCHAR | İşe başlangıç tarihi |
| depertman | VARCHAR | Çalıştığı departman |
| telefon | VARCHAR | İletişim telefonu |
| cikis_tarihi | VARCHAR | İşten çıkış tarihi |

## Kurulum

### Gereksinimler

1. **Visual Studio** (2015 veya üzeri)
2. **.NET Framework 4.5.2** veya üzeri
3. **MySQL Server** (localhost'ta çalışıyor olmalı)
4. **MySQL Connector/NET** (MySql.Data.dll)

### Adımlar

1. Projeyi klonlayın veya indirin:
```bash
git clone <repository-url>
```

2. MySQL veritabanını oluşturun:
```sql
CREATE DATABASE personel;
USE personel;

CREATE TABLE personeltakip (
    id INT AUTO_INCREMENT PRIMARY KEY,
    personel_adi VARCHAR(100),
    personel_soyadi VARCHAR(100),
    baslangic_tarihi VARCHAR(50),
    depertman VARCHAR(100),
    telefon VARCHAR(20),
    cikis_tarihi VARCHAR(50)
);
```

3. `MainWindow.xaml.cs` dosyasındaki veritabanı bağlantı bilgilerini kontrol edin:
```csharp
baglanti = new MySqlConnection("SERVER=localhost;DATABASE=personel;Uid=root;Pwd=");
```
   - MySQL kullanıcı adı ve şifrenizi güncelleyin (gerekirse)

4. Visual Studio'da projeyi açın ve derleyin (Build)

5. Uygulamayı çalıştırın (F5)

## Kullanım

### Personel Ekleme

1. Form alanlarını doldurun:
   - Personel Adı
   - Personel Soyadı
   - Başlangıç Tarihi
   - Departman
   - Telefon
   - Çıkış Tarihi

2. **KAYDET** butonuna tıklayın

3. Başarılı ekleme durumunda "Eklendi" mesajı görüntülenecek ve liste güncellenecektir

### Personel Silme

1. DataGrid'den silmek istediğiniz personel kaydını seçin

2. **SİL** butonuna tıklayın

3. Kayıt veritabanından silinecek ve liste güncellenecektir

## Proje Yapısı

```
tugbaarzuyilmazpersonel/
├── MainWindow.xaml          # Ana pencere arayüzü
├── MainWindow.xaml.cs       # Ana pencere kod mantığı
├── App.xaml                 # Uygulama tanımlaması
├── App.xaml.cs              # Uygulama başlangıç kodu
├── App.config               # Uygulama yapılandırması
├── tugbaarzuyilmazpersonel.csproj  # Proje dosyası
├── Properties/              # Proje özellikleri
└── img/                     # Görsel dosyaları
    └── goktepeliler44.jpg
```

## Önemli Notlar

- Veritabanı bağlantı bilgileri kod içinde sabit olarak tanımlanmıştır. Üretim ortamında bu bilgileri yapılandırma dosyasına taşımanız önerilir.
- SQL injection saldırılarına karşı koruma için parametreli sorgular kullanılması önerilir.
- Uygulama şu anda sadece localhost MySQL sunucusuna bağlanmaktadır.

## Geliştirici

Tugba Arzu Yılmaz

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.
