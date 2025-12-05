 ImageMathProject

ImageMathProject, C# kullanılarak geliştirilmiş temel bir görüntü işleme uygulamasıdır.
Kullanıcı bir resmi yükleyebilir, gri tona dönüştürebilir ve Sobel algoritması ile kenar tespiti yapabilir.
Uygulama Windows Forms üzerinde çalışmaktadır ve görüntü işleme algoritmaları matematiksel olarak manuel şekilde uygulanmıştır.

🖼 Özellikler

📁 Resim Yükleme
Kullanıcı bilgisayarından bir görsel seçip arayüzde görüntüleyebilir.

⚫ Gri Tonlama (Grayscale)
Görüntü, RGB bileşenlerinden ağırlıklı ortalama alınarak gri tonlara dönüştürülür.

✨ Sobel Kenar Algılama (Edge Detection)
Sobel filtresi kullanılarak görüntüdeki yatay ve dikey kenarlar tespit edilir.

🎛 Dinamik Arayüz
Form üzerindeki tüm bileşenler kod ile oluşturulmuştur.
Designer kullanılmadan oluşturulan dinamik UI, kod okunabilirliğini artırır.

📚 Kullanılan Teknolojiler

C# (.NET / WinForms)

System.Drawing kütüphanesi

Bitmap piksel işleme

Sobel filtresi (Gx–Gy konvolüsyon)

Weighted RGB grayscale dönüşümü

🧠 Görüntü İşleme Mantığı
🔹 1. Gri Tonlama

Her pikselde şu matematiksel formül uygulanır:

Gray = 0.3 * R + 0.59 * G + 0.11 * B


Bu yöntem insan gözünün renk algısına göre optimize edilmiştir.

🔹 2. Sobel Kenar Algılama

Yatay ve dikey gradyanlar için Sobel çekirdekleri:

Gx:

-1  0  1
-2  0  2
-1  0  1


Gy:

-1 -2 -1
 0  0  0
 1  2  1


Her piksel üzerinde şu işlem yapılır:

magnitude = |sumX| + |sumY|
if magnitude > threshold → beyaz
else → siyah


Bu sayede görüntüdeki belirgin kenarlar ortaya çıkar.

🖥 Ekran Görüntüsü

GitHub’a şu resmi ekleyebilirsin (proje ekranından aldığın görüntü):

![ImageMathProject Screenshot](example.png)


▶️ Nasıl Çalışır?

Resim Yükle butonuna tıklayın

Görüntü sol tarafta görünür

Gri Yap ile resim grayscale'a dönüşür

Kenar Bul ile Sobel edge detection sonucu sağ tarafta gösterilir

🗂 Proje Yapısı
ImageMathProject/
│
├── Form1.cs                  # Uygulama mantığı ve UI oluşturma
├── Form1.Designer.cs         # WinForms designer dosyası
├── Program.cs                # Uygulama başlangıç noktası
└── ImageMathProject.csproj   # Proje dosyası

📝 Amaç

Bu proje, görüntü işleme ve matematiksel konvolüsyon mantığını anlamak için hazırlanmış basit bir örnektir.
Eğitim amaçlıdır ve makine öğrenmesi projelerine başlangıç için güçlü bir temel sağlar.

👤 Geliştirici

GitHub: @idilkinem
