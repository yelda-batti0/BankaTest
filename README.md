# 💳 Bankamatik Simülasyonu (BankaTest)

C# Windows Forms ve SQL Server kullanılarak geliştirilmiş basit bir bankamatik (ATM) simülasyon uygulamasıdır. Kullanıcı kaydı, giriş, hesaplar arası para transferi ve işlem geçmişi takibi gibi temel banka işlemlerini içerir.

## 📋 Özellikler

- ✅ Kullanıcı kayıt sistemi (otomatik hesap numarası üretimi)
- ✅ Hesap numarası ve şifre ile güvenli giriş
- ✅ Hesaplar arası para transferi
- ✅ Anlık bakiye güncelleme
- ✅ Gelen ve giden işlemlerin DataGridView üzerinde anlık listelenmesi
- ✅ İşlem geçmişi (tarih, tutar, gönderen/alıcı bilgisi)

## 🛠️ Kullanılan Teknolojiler

- **Dil:** C#
- **Framework:** .NET Windows Forms
- **Veritabanı:** Microsoft SQL Server
- **IDE:** Visual Studio

## 📂 Proje Yapısı

Proje üç ana formdan oluşmaktadır:

| Form | Açıklama |
|------|----------|
| **Form1** | Giriş ekranı – Hesap numarası ve şifre ile sisteme giriş yapılır. |
| **Form2** | Ana panel – Kullanıcı bilgileri, para transferi ve işlem geçmişi gösterilir. |
| **Form3** | Kayıt ekranı – Yeni kullanıcı oluşturma ve rastgele hesap numarası üretme. |

## 🗄️ Veritabanı Yapısı

Veritabanı adı: **DbBankamatik**

### TBLKISILER (Kullanıcı Bilgileri)
| Sütun | Tip |
|-------|-----|
| AD | VARCHAR |
| SOYAD | VARCHAR |
| TC | VARCHAR |
| TELEFON | VARCHAR |
| HESAPNO | VARCHAR |
| SIFRE | VARCHAR |

### TBLHESAP (Hesap Bakiyeleri)
| Sütun | Tip |
|-------|-----|
| HESAPNO | VARCHAR |
| BAKIYE | DECIMAL |

### TBLISLEMLER (İşlem Geçmişi)
| Sütun | Tip |
|-------|-----|
| ID | INT (Identity) |
| GONDERENHESAP | VARCHAR(20) |
| ALICIHESAP | VARCHAR(20) |
| TUTAR | DECIMAL(18,2) |
| TARIH | DATETIME (Default: GETDATE()) |

### Tablo Oluşturma Sorgusu

```sql
CREATE TABLE TBLISLEMLER (
    ID INT IDENTITY(1,1) PRIMARY KEY,
    GONDERENHESAP VARCHAR(20),
    ALICIHESAP VARCHAR(20),
    TUTAR DECIMAL(18,2),
    TARIH DATETIME DEFAULT GETDATE()
)
```

## 🚀 Kurulum

1. Bu repository'yi klonlayın:
   ```bash
   git clone https://github.com/yelda-batti0/BankaTest.git
   ```

2. SQL Server'da `DbBankamatik` adında bir veritabanı oluşturun.

3. Yukarıdaki tabloları (TBLKISILER, TBLHESAP, TBLISLEMLER) oluşturun.

4. Projeyi Visual Studio ile açın.

5. `Form1.cs`, `Form2.cs` ve `Form3.cs` dosyalarındaki bağlantı cümlesini kendi SQL Server bilgilerinize göre güncelleyin:
   ```csharp
   SqlConnection baglanti = new SqlConnection("Data Source=.;Initial Catalog=DbBankamatik;Integrated Security=True");
   ```

6. Projeyi derleyin ve çalıştırın (F5).

## 🎯 Kullanım

1. **Yeni Kullanıcı Kaydı:** Giriş ekranındaki "Kayıt Ol" linkine tıklayın, bilgilerinizi girin ve "Hesap No Üret" butonuyla rastgele bir hesap numarası alın.
2. **Giriş Yapma:** Hesap numaranızı ve şifrenizi girerek sisteme giriş yapın.
3. **Para Gönderme:** Ana ekranda transfer yapacağınız hesap numarasını ve tutarı girin, "Gönder" butonuna basın.
4. **İşlem Takibi:** Yapılan işlemler "Gelenler" ve "Gönderilenler" tablolarına anlık olarak yansır.

## 📸 Ekran Görüntüleri

<img width="755" height="704" alt="Ekran görüntüsü 2026-04-25 145944" src="https://github.com/user-attachments/assets/cd9a61dc-8063-48d2-8b4a-6ecc91f283a8" />
<img width="1622" height="749" alt="Ekran görüntüsü 2026-04-25 145911" src="https://github.com/user-attachments/assets/092129b6-0a4b-4c5f-85de-e2d166ecdb8d" />
<img width="848" height="456" alt="Ekran görüntüsü 2026-04-25 145704" src="https://github.com/user-attachments/assets/b461f48b-7211-42f8-9485-744b023858d0" />


## 🔮 Geliştirilebilecek Özellikler

- [ ] Bakiye yetersizliği kontrolü
- [ ] Şifre hash'leme (güvenlik)
- [ ] Tutar giriş doğrulama (TryParse)
- [ ] Bakiye gösterimi
- [ ] Tarih filtresi ile işlem arama
- [ ] Para çekme / yatırma işlemleri
- [ ] Hesap özeti (PDF çıktı)
- [ ] Çoklu dil desteği

## 📝 Notlar

Bu proje öğrenme amaçlı geliştirilmiştir. Gerçek bir bankacılık uygulamasında kullanılabilecek seviyede güvenlik önlemleri içermez (örneğin şifreler düz metin olarak saklanmaktadır).

## 👤 Geliştirici

Bu proje kişisel öğrenme amaçlı geliştirilmiştir.

## 📄 Lisans

Bu proje açık kaynaklıdır ve eğitim amaçlı kullanılabilir.
