# GEÇİT · Son kalite turu

29 Aralık 2026 · Drift

Kameranın oyuncu bakışına göre düşey ve yana salınımını 92 ms zaman sabitiyle süzdüm. Hızlı dönüşte düzeltme azalıyor. MOUNT ölçümlerinde 9–15 saniye boyunca kareler arası açısal değişimin standart sapması düşeyde 0,164° → 0,113°, yana yatışta 0,154° → 0,117° oldu. Bunlar filtre öncesi ve sonrası değerler. Gerçek GoPro ile eşdeğerlik ölçülmedi. [370. kare](Mount.jpg) ve [yerel sesli karşılaştırma](../Gecit/Logs/Stabilization.mp4) sağda yeni görüntüyü gösteriyor.

Windows derlemesinde 152 kontrol geçti. RTX 3050 Laptop üzerinde 120 karelik 1080p ekran dışı testler 74,8 FPS ve 279 MiB ayrılmış bellek gösterdi. Bu kısa test sürekli performansı ölçmüyor. Stereo kaydın 9–15 saniye arasında ortalama seviye -27,7 dB, tepe -11,1 dB.

Gelecek turlarda -survey ve -survey -receiver komutlarına -offscreen-test ekle. Unity penceresini gizli tut. Bu test doğrudan kamera yüzeyini alır ve IMGUI katmanını içermez. Dürbün maskesini bu kayıttan değerlendirme. Normal oyunda arayüz korunur. Sabit kayıt dizinlerini tekrar kullan. Dağıtım paketi ve tanıtım videosu 6.1 sürümünde kaldı.

Kullanıcının son önceliği gerçek GoPro kaydı. Sonraki hedef 12–15 saniyede adımın düşey konum sıçramalarını ve eğimde görüntünün salınımını incelemek.
