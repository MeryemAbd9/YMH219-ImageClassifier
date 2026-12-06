# YMH219-ImageClassifier

ML.NET kullanarak bir görüntünün **kedi (Cat)** mi **köpek (Dog)** mi olduğunu tahmin eden Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevidir.

## Kullanılan Teknolojiler
- Visual Studio 2026, C# / .NET, Windows Forms
- NuGet paketleri:
  - Microsoft.ML 6.0.0
  - Microsoft.ML.ImageAnalytics 6.0.0
  - Microsoft.ML.Vision 6.0.0
  - SciSharp.TensorFlow.Redist
- Model: MobileNetV2 (ImageClassificationTrainer), kodla eğitildi

## Veri Seti ve Eğitim Ortamı
- Veri seti: Kaggle "Cats-And-Dogs-Mini-Dataset" (2 kategori: Cat, Dog; her kategoride 500 görüntü)
- Eğitimde her kategoriden 100 görüntü kullanıldı (toplam 200), %80 eğitim / %20 doğrulama
- 10 epoch, batch size 10
- Ortam: CPU (AMD Ryzen 5 7520U, 16 GB RAM), eğitim süresi yaklaşık 10 dakika

## Kurulum ve Çalıştırma
1. Depoyu klonlayın ve `YMH219-ImageClassifier.sln` dosyasını Visual Studio ile açın.
2. NuGet paketleri otomatik geri yüklenir, ardından projeyi derleyin.
3. Veri setini indirip şu yapıda bir klasöre koyun: `Dataset\Cat` ve `Dataset\Dog`.
4. `Form1.cs` içindeki `dataset` yolunu kendi klasörünüze göre düzenleyin.
5. Uygulamayı çalıştırın (F5) ve **Modeli Eğit** düğmesine basın. Eğitim bitince `model.zip` oluşur.
6. **Modeli Yükle**, ardından **Görüntü Seç** düğmesine basıp bir görüntü seçin.

Not: `model.zip` depoya eklenmemiştir, ilk çalıştırmada eğitilmesi gerekir.

## Temel Özellikler
- Kodla model eğitimi (`MLService.Train`)
- Eğitilen modeli yükleme ve tahmin (`MLService.LoadModel`, `MLService.Predict`)
- Seçilen görüntüyü PictureBox içinde gösterme
- Tahmin edilen etiket ve güven skorunu (%) gösterme
- Hata yönetimi: veri seti klasörü, model dosyası veya görüntü bulunamazsa uyarı mesajı

## Ekran Görüntüleri
![Kedi tahmini](screenshots/screenshot1.png)
![Köpek tahmini](screenshots/screenshot2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Veri seti yolu kodda sabit yazılmıştır.
- Eğitim CPU'da yapıldığı için süre kısaltmak adına küçük bir alt küme kullanılmıştır.
- Yalnızca iki kategori vardır; tüm sınıfların skorlarını listeleme ve toplu tahmin eklenebilir.

## Öğrenci
Ad Soyad: Meryem Abdurrahman
Öğrenci No: 250541605